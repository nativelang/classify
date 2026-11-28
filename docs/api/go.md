# Go API

`classify.Classify(text string, categories []string) (*string, error)`

Pass the text and a slice of category names. Check the error first. If it is nil, the returned pointer holds the selected name, or is nil when there’s no match.

## Category descriptions and scores

`classify.ClassifyDetailed(text, categories, minScore)` accepts a `[]classify.Category` with `ID`, `Description` and `Examples`. Pass a pointer to a threshold, or `nil` for the default. On success the result has `Status`, `Category`, `Score`, `Probabilities[id]` and `UnknownProbability`. The category and score pointers are nil for no match. See [how the scores work](../API.md#get-a-score-for-every-category).

[Install and try the Go example](../../examples/go/)
