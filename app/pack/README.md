# Build the background service

The language packages download a service executable when a user enables faster startup. To build it for macOS, Linux and Windows on x64 and ARM64, run this from the repository root.

```sh
python3 app/pack/build.py dist
```

This verifies each archive against the checksums used by the language packages. Each archive contains the executable and license notices for Classify and the Go toolchain.

When preparing a new service release, update the tag in `app/pack/launcher.sh` and `app/pack/launcher.ps1`. Regenerate the checksums and package launchers.

```sh
python3 app/pack/build.py dist --write-pins
python3 app/sync_releases.py
```

Commit the changes for review. The [release workflow](../../.agents/skills/nativelang-release/SKILL.md) builds and publishes the archives from the reviewed source.
