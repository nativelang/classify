# Prepare the Java package for Maven Central

The [release workflow](../../.agents/skills/nativelang-release/SKILL.md) builds, signs and publishes the Java package. To reproduce the bundle locally, use the same Python, JDK and Gson dependency as the [workflow](../../.github/workflows/publish-packages.yml) and [Java build script](build.sh). You also need GnuPG and a signing key available locally.

From the repository root, pass the path to the Gson JAR, your key’s full fingerprint and a new output filename.

```sh
python3 bindings/java/central-bundle.py gson-2.15.0.jar "$SIGNING_FINGERPRINT" classify-central.zip
```

The script checks the compiled JAR against the release checksum. The ZIP includes the JAR, package metadata, source code, Javadoc, signatures and checksums. [Maven Central signing requirements](https://central.sonatype.org/publish/requirements/gpg/)
