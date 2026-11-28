# Run Classify as an HTTP server

Use this server when your app sends HTTP requests to Classify. If you already call Classify through a language package and want faster startup between runs, [enable the background service](../docs/service.md).

## Install and start

Open a terminal in an empty folder. The installer downloads the model (about 1.6 GB) and puts the server in a folder called `classify-server`.

**macOS or Linux**

```sh
curl -fLO https://raw.githubusercontent.com/nativelang/classify/df1003c024ff9db2cb203589ed671c142d59f7bb/self-hosting/install.sh && sh install.sh
./classify-server/start
```

<details>
<summary>Windows</summary>

Open PowerShell in an empty folder and run these commands.

```powershell
curl.exe -fLO https://raw.githubusercontent.com/nativelang/classify/df1003c024ff9db2cb203589ed671c142d59f7bb/self-hosting/install.cmd
if ($LASTEXITCODE -eq 0) { .\install.cmd }
.\classify-server\start.cmd
```

If Windows reports a missing Visual C++ DLL, install the [Microsoft Visual C++ Redistributable](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist) for your processor and start the server again.

</details>

Leave the terminal open. When the [health page](http://127.0.0.1:8080/health) shows `ok`, [send a classification request](../docs/api/http.md) from a second terminal. Press Ctrl+C in the server terminal to stop it.

## Use a different port

If port 8080 is busy, add `--port 9090` to the start command. Use `http://127.0.0.1:9090/v1/classify` for your requests.

To run Classify in a container or install from a downloaded archive, see [Docker and manual installation](manual.md).
