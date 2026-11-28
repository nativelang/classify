# C# API

`Classifier.Classify(string text, params string[] categories)`

Pass the text followed by the category names. The method returns the selected name, or `null` if there’s no match. Reuse the same `Classifier` for multiple calls. Declare it with `using` to release it when you’re done. An error reported by Classify throws `IOException`.

## Category descriptions and scores

`model.ClassifyDetailed(text, categories, minScore)` accepts an `IReadOnlyList<Category>`. Construct each category with its ID, description and sample strings. The threshold is optional. Read `Status`, `Category`, `Score`, `Probabilities[id]` and `UnknownProbability` from the result. See [how the scores work](../API.md#get-a-score-for-every-category).

[Install and try the C# example](../../examples/csharp/)
