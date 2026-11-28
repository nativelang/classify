"""Assemble a signed Maven Central bundle of Classify's v0.4.0 Java release."""

import argparse
import hashlib
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
from zipfile import ZIP_DEFLATED, ZipFile


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("gson", type=Path, help="Gson 2.15.0 JAR")
    parser.add_argument("fingerprint", help="full fingerprint of the release signing key")
    parser.add_argument("output", type=Path, help="new output ZIP")
    args = parser.parse_args()
    if not re.fullmatch(r"(?:[0-9a-fA-F]{40}|[0-9a-fA-F]{64})", args.fingerprint):
        parser.error("supply a full signing key fingerprint")
    if args.output.exists():
        parser.error("output already exists")

    java = Path(__file__).resolve().parent
    root = java.parent.parent
    gson = args.gson.resolve()
    package = Path("io/nativelang/classify")
    artifact = "classify-0.4.0"
    prefix = "io/github/nativelang/classify/0.4.0"

    with tempfile.TemporaryDirectory(dir=args.output.resolve().parent) as tmp:
        work = Path(tmp)
        files = work / "artifacts"
        subprocess.run(["sh", java / "build.sh", gson, files], check=True)
        binary = files / f"{artifact}.jar"
        if hashlib.sha256(binary.read_bytes()).hexdigest() != (
            "c95125404fac5b37ba2fd968c849f17e237df7e89d8f85e11bd0151dc08b8d20"
        ):
            raise SystemExit("Binary differs from the v0.4.0 release. Use the documented JDK and source.")

        date = "--date=2020-01-01T00:00:00Z"
        sources = work / "sources"
        (sources / package).mkdir(parents=True)
        source = java / "src" / package / "Classifier.java"
        if hashlib.sha256(source.read_bytes()).hexdigest() != (
            "83141b6077c1195d7928574de08b3c206a3b3273d9d12648d09ca804061a48c8"
        ):
            raise SystemExit("Java source differs from the v0.4.0 release.")
        shutil.copyfile(source, sources / package / "Classifier.java")
        for resource in ("bootstrap.sh", "install.ps1"):
            shutil.copyfile(root / "app" / resource, sources / package / resource)
        docs = work / "docs"
        subprocess.run(["javadoc", "-quiet", "-notimestamp", "--release", "21",
                        "-classpath", gson, "-d", docs, sources / package / "Classifier.java"], check=True)
        for folder, classifier in [(sources, "sources"), (docs, "javadoc")]:
            shutil.copyfile(root / "LICENSE", folder / "LICENSE")
            subprocess.run(["jar", "--create", date, "--file", files / f"{artifact}-{classifier}.jar",
                            "-C", folder, "."], check=True)
        shutil.copyfile(java / "central.pom", files / f"{artifact}.pom")

        for path in sorted(files.iterdir()):
            command = ["gpg", "--armor", "--local-user", args.fingerprint, "--detach-sign", str(path)]
            passphrase = os.environ.get("CENTRAL_SIGNING_PASSPHRASE")
            if passphrase is None:
                subprocess.run(command, check=True)
            else:
                command[1:1] = ["--batch", "--pinentry-mode", "loopback", "--passphrase-fd", "0"]
                subprocess.run(command, input=(passphrase + "\n").encode(), check=True)
            data = path.read_bytes()
            for algorithm in ("md5", "sha1", "sha256", "sha512"):
                checksum = hashlib.new(algorithm, data).hexdigest()
                Path(f"{path}.{algorithm}").write_text(checksum, encoding="ascii")

        bundle = work / "bundle.zip"
        with ZipFile(bundle, "w", ZIP_DEFLATED) as archive:
            for path in sorted(files.iterdir()):
                archive.write(path, f"{prefix}/{path.name}")
        # Expose the complete bundle without replacing an existing file.
        args.output.hardlink_to(bundle)


if __name__ == "__main__":
    main()
