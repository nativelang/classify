# Local API reference

`POST /v1/classify` accepts a JSON object with `text`, `categories` and optional `settings`. It returns a JSON classification result. [Start the server and send your first request with curl](../../examples/api/).

## Get scores for every category

To try descriptions, two example reviews per category, a minimum score and all category scores, download [sentiment.json](../../examples/api/sentiment.json). From its folder on macOS or Linux, run this command.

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
