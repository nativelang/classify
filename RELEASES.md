# Manual downloads and checksums

The language packages and the [HTTP server installer](self-hosting/README.md) download the model automatically. Use this page when downloading files yourself, for example to [build a C app](examples/c/BUILD.md).

<a id="free-downloads"></a>

## Choose a model

**Compact** is the default model used by the language packages (about 1.6 GB). **Standard** is a larger optional model (about 2.5 GB). For a C app you need the model ZIP and the matching C library for your computer.

| Model ZIP (single file) | Bytes | SHA-256 |
| --- | ---: | --- |
| [Compact](https://huggingface.co/nativelang/classify-models/resolve/47ab2a3f4280647a64e6ac307f262a74a1b4694e/models/dm-classify-compact-r3.zip) | 1,578,269,501 | `37f6090c9760d46543fff5587ba1cdeef84cf55e02723a5923a3c866364deaa9` |
| [Standard](https://huggingface.co/nativelang/classify-models/resolve/47ab2a3f4280647a64e6ac307f262a74a1b4694e/models/dm-classify-standard-r1.zip) | 2,450,864,999 | `1345fb5f8a2ec9ee30d46acc8ec4bcc28991a0c4442353d5652f83d2ce36de40` |

GitHub also carries the [Compact ZIP](https://github.com/nativelang/classify-artifacts/releases/download/v0.1.0-dm-classify-compact-r3-model/dm-classify-compact-r3.zip) and the [Standard ZIP in two parts](https://github.com/nativelang/classify-artifacts/releases/tag/v0.1.0-dm-classify-standard-r1-model-manual). To [join the two parts](self-hosting/manual.md#join-the-two-parts), use the model release’s index checksum `28c96430f276902fbd88aba50110bc73af6cec3cacc6aa2445baa09e911ecb2f`. Check the completed ZIP against the table.

## Find the C library for your computer

The [C SDK downloads](examples/c/BUILD.md) include the typed C header and the library for your processor. Download [SHA256SUMS](https://github.com/nativelang/classify-artifacts/releases/download/c-sdk-v0.2.0/SHA256SUMS) and compare the entry for your SDK with its local checksum. The SHA-256 of the checksum file is `c1141cd9701574ffac58baa606446474f9cbc27f9b9cb61bbbe9b65438d760b4`.

| Operating system | Command |
| --- | --- |
| macOS | `shasum -a 256 classify-c-sdk-*.tar.gz` |
| Linux | `sha256sum classify-c-sdk-*.tar.gz` |
| Windows (PowerShell) | `Get-FileHash classify-c-sdk-*.zip -Algorithm SHA256` |

## Hardware-specific C libraries

The default library selects supported CPU instructions on Linux and can use the GPU on Apple silicon. To run on the Mac CPU, set `CLASSIFY_DEVICE=cpu` before starting your app.

The separate accelerated SDKs below expose the JSON function `classify_infer` and use the same model ZIPs. Their Metal builds require Apple Silicon, a compatible GPU and macOS 26 or later. Their Linux x86-64-v3 builds require a CPU and OS with x86-64-v3 support. Each index includes the SDK URL and checksum.

| Accelerated SDK | Index SHA-256 |
| --- | --- |
| [Compact · Metal](https://github.com/nativelang/classify-artifacts/releases/download/v0.1.0-dm-classify-compact-r3-metal/downloads.json) | `5462da008089d91c6f4d8ee319c003c6828db777aa0482f988c6011c3533e829` |
| [Standard · Metal](https://github.com/nativelang/classify-artifacts/releases/download/v0.1.0-dm-classify-standard-r1-metal/downloads.json) | `8b5d69b58e586750fb9e335840b56cb2465601ea66bd45d83f151964f7690a4f` |
| [Compact · Linux x86-64-v3](https://github.com/nativelang/classify-artifacts/releases/download/v0.1.0-dm-classify-compact-r3-v3/downloads.json) | `c4eca4254259073724ffcd530002e7945aa5ba6e211d537bb612b9dcbd65853d` |
| [Standard · Linux x86-64-v3](https://github.com/nativelang/classify-artifacts/releases/download/v0.1.0-dm-classify-standard-r1-v3/downloads.json) | `fa23357c598ed0d52572b5b54b1adb7a0e340d6abce41e5f9383b33d065762b5` |

<a id="make-a-c-call-on-apple-silicon"></a>

## Build the C example

Download the SDK and model for your platform, then [build and run the C example](examples/c/BUILD.md).

## Major release testing

To compare both models across the supported platforms, [run the release qualification suite](release/qualification/README.md).

## Licenses

The public code and guides use the [MIT License](LICENSE). See each model or binary download for its terms and third-party notices.
