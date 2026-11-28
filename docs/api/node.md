# JavaScript and TypeScript API

`await classify(text, categories)`

Pass a string and an array of categories. Each category can be a name or a [description with an ID](../API.md#choose-categories). The promise resolves to the selected name or ID, or `null` if there’s no match.

If classification fails, the promise rejects. For errors reported by Classify, `error.code` identifies the problem and `error.message` explains it.

## Category descriptions and scores

`await classifyDetailed(text, categories, {minScore})` returns a `Classification`. The settings argument is optional. Read `category`, `score`, `status`, `probabilities[id]` and `unknownProbability`. See [how the scores work](../API.md#get-a-score-for-every-category).

[Install and try the Node.js example](../../examples/node/)
