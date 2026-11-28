# Speed up startup between runs

If you run a script repeatedly, Classify can keep the model in memory after the script exits. Set the following variable in the terminal you use to launch your app.

**macOS or Linux**

```sh
export NATIVELANG_CLASSIFY_SERVICE=1
```

<details>
<summary>Windows</summary>

Open PowerShell and run this command.

```powershell
$env:NATIVELANG_CLASSIFY_SERVICE = '1'
```

</details>

Run your usual classification code. The first call starts the background service and loads the model. Other apps running under your account with this setting reuse it. After 15 minutes without a request, Classify frees the memory. The next call loads the model again.

## Check or stop the service

After your first call, use `status` to see whether the model is ready and how many requests it has handled. Use `logs` if startup fails, `stop` to free memory now, or `start` to load the model before running your app.

**macOS or Linux**

```sh
~/.nativelang/classify/bin/classify service status
```

<details>
<summary>Windows</summary>

```powershell
& "$env:USERPROFILE\.nativelang\classify\bin\classify.exe" service status
```

</details>

Replace `status` with the command you need. Stopping the service keeps the downloaded model on disk.

## Choose a port (optional)

Classify finds a free port on your computer. Apps find the service automatically. If you need a fixed port, stop the running service and set `NATIVELANG_CLASSIFY_PORT` before your next call.

**macOS or Linux**

```sh
export NATIVELANG_CLASSIFY_PORT=9090
```

<details>
<summary>Windows</summary>

```powershell
$env:NATIVELANG_CLASSIFY_PORT = '9090'
```

</details>

If another program is using that port, remove the port setting and let Classify choose a free one.
