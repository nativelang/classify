# Build the C example

## Download the SDK and model

The C example needs two downloads. The SDK contains the C header and library for your processor. The model contains the data Classify uses to choose a category.

Start with a clean copy of the example.

```sh
git clone https://github.com/nativelang/classify.git
cd classify
```

Save one SDK and the model ZIP in this folder. Choose the SDK for the app you’re building. On macOS or Linux, `uname -m` shows `arm64` or `aarch64` for ARM64, or `x86_64` for x64.

| Platform | Portable C SDK | Model ZIP |
| --- | --- | --- |
| Linux | [ARM64 SDK][linux-arm] · [x64 SDK][linux-x64] | [Model ZIP][compact] |
| macOS 15+ | [Apple Silicon SDK][mac-arm] · [Intel SDK][mac-x64] | [Model ZIP][compact] |
| Windows | [ARM64 SDK][win-arm] · [x64 SDK][win-x64] | [Model ZIP][compact] |

Verify the two downloads using the [model checksum and SDK manifest for your platform](../../RELEASES.md#free-downloads). Then build with the commands for your operating system.

## Linux

Use a C compiler and glibc and libstdc++ compatible with Debian 12 (Bookworm). On Debian, `apt install build-essential unzip` installs the build and extraction tools.

```sh
mkdir sdk
tar -xzf classify-runtime-0.1.1-*-unknown-linux-gnu.tar.gz -C sdk
unzip -q dm-classify-compact-r3.zip -d model
cc -std=c11 -Isdk/include examples/c/sentiment.c -Lsdk/lib -lclassify_core \
  '-Wl,-rpath,$ORIGIN/sdk/lib' -o sentiment-example
./sentiment-example model/profile.json
```

Keep the single quotes around the linker flag so Linux looks for the library relative to the executable.

## macOS

Install the Xcode Command Line Tools if you need a C compiler (`xcode-select --install`).

```sh
mkdir sdk
tar -xzf classify-runtime-*-apple-darwin.tar.gz -C sdk
unzip -q dm-classify-compact-r3.zip -d model
cc -std=c11 -Isdk/include examples/c/sentiment.c -Lsdk/lib -lclassify_core \
  -Wl,-rpath,@executable_path/sdk/lib -o sentiment-example
./sentiment-example model/profile.json
```

<details>
<summary>Windows build instructions</summary>

Open a Visual Studio 2022 Developer PowerShell targeting the SDK architecture. Install the matching [Microsoft Visual C++ v14 Redistributable](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist) on the machine that will run the app.

```powershell
$sdkZip = (Get-Item .\classify-runtime-0.1.0-*-pc-windows-msvc.zip).FullName
Expand-Archive -LiteralPath $sdkZip -DestinationPath sdk
mkdir model
tar.exe -xf dm-classify-compact-r3.zip -C model
cl /nologo /std:c11 /TC /Isdk\include examples\c\sentiment.c sdk\lib\classify_core.lib /Fe:sentiment-example.exe
Copy-Item sdk\bin\classify_core.dll .
.\sentiment-example.exe model\profile.json
```

Keep the DLL next to the executable so Windows can load it when the program starts.

</details>

The program prints a JSON result with `"category":"negative"`. Keep the model files and license notices together when you distribute your app.

[linux-arm]: https://github.com/nativelang/classify-artifacts/releases/download/v0.1.1-dm-classify-compact-r3/classify-runtime-0.1.1-aarch64-unknown-linux-gnu.tar.gz
[linux-x64]: https://github.com/nativelang/classify-artifacts/releases/download/v0.1.1-dm-classify-compact-r3/classify-runtime-0.1.1-x86_64-unknown-linux-gnu.tar.gz
[mac-arm]: https://github.com/nativelang/classify-artifacts/releases/download/v0.1.1-dm-classify-compact-r3/classify-runtime-0.1.1-aarch64-apple-darwin.tar.gz
[mac-x64]: https://github.com/nativelang/classify-artifacts/releases/download/v0.1.0-dm-classify-compact-r3-desktop/classify-runtime-0.1.0-x86_64-apple-darwin.tar.gz
[win-arm]: https://github.com/nativelang/classify-artifacts/releases/download/v0.1.0-dm-classify-compact-r3-desktop/classify-runtime-0.1.0-aarch64-pc-windows-msvc.zip
[win-x64]: https://github.com/nativelang/classify-artifacts/releases/download/v0.1.0-dm-classify-compact-r3-desktop/classify-runtime-0.1.0-x86_64-pc-windows-msvc.zip
[compact]: https://huggingface.co/nativelang/classify-models/resolve/47ab2a3f4280647a64e6ac307f262a74a1b4694e/models/dm-classify-compact-r3.zip
