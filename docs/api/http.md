# HTTP API

[Start the HTTP server](../../self-hosting/README.md), then send a JSON request to `POST /v1/classify`. The server listens on port 8080 by default.

**macOS or Linux**

```sh
curl http://127.0.0.1:8080/v1/classify \
  -H 'Content-Type: application/json' \
  -d '{"text":"This is a terrible movie","categories":["positive","negative","neutral"]}'
```

<details>
<summary>Windows</summary>

```powershell
$body = '{"text":"This is a terrible movie","categories":["positive","negative","neutral"]}'
Invoke-RestMethod -Uri http://127.0.0.1:8080/v1/classify -Method Post -ContentType application/json -Body $body
```

</details>

## Example response

```json
{"status":"matched","category":"negative","score":0.9844168916948893,"source":"self_hosted"}
```

To try descriptions, two example reviews per category, a minimum score and all category scores, download [sentiment.json](../../examples/http/sentiment.json). From its folder on macOS or Linux, run this command.

```sh
curl http://127.0.0.1:8080/v1/classify -H 'Content-Type: application/json' -d @sentiment.json
```

<details>
<summary>Windows</summary>

```powershell
Invoke-RestMethod -Uri http://127.0.0.1:8080/v1/classify -Method Post `
  -ContentType application/json -InFile sentiment.json
```

</details>

The category is `negative`. The exact score can vary. See the [API reference](../API.md) to define categories, set a minimum score or request alternatives.

## Response codes

| HTTP status | Meaning |
| --- | --- |
| 200 | The request succeeded. Read `category` for the match. When no category fits, `status` is `unknown` and `category` is `null`. |
| 400 | The request is invalid, for example if the category list is empty. Read `error.message` for what to change. The error code is `invalid_argument`. |
| 503 | Classify couldn’t complete the request. The error code is `unavailable`. Read `error.message` for the reason. |
