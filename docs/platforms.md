# Supported platforms

Use the same [language package](../README.md#examples) on any of these computers. Classify picks the download for your processor.

| Operating system | Supported processors |
| --- | --- |
| macOS 15 or later | Apple silicon and Intel |
| Linux compatible with Debian 12 | 64-bit Intel or AMD (x64), and ARM64 |
| Windows | 64-bit Intel or AMD (x64), and ARM64 |

The first call downloads about 1.6 GB. Other projects you run under the same user account reuse that download and can work offline.

## Language requirements

| Language | What you need |
| --- | --- |
| Python | Python 3.9 or later |
| JavaScript or TypeScript | Node.js 22.18 or later |
| Java | Java 21 or later |
| C# | .NET 10 |
| Go | Go 1.20 or later |
| Rust | Cargo |

<details>
<summary>Linux on a minimal installation</summary>

The first download uses `curl`, `tar`, `sha256sum` and `flock`. The model needs the C and C++ system libraries (`glibc` and `libstdc++`) provided by Debian 12 or a compatible distribution.

</details>

<details>
<summary>Windows reports a missing Visual C++ DLL</summary>

Install the [Microsoft Visual C++ Redistributable](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist) for your app’s processor (x64 or ARM64), then run your app again.

</details>
