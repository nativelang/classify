# Java API

`Classifier.classify(String text, String... categories)`

Pass the text followed by the category names. The method returns the selected name, or `null` if there’s no match. Reuse the same `Classifier` for multiple calls. A try-with-resources block closes it when you’re done. A classification failure throws `IOException`.

## Category descriptions and scores

`model.classifyDetailed(text, categories, minScore)` accepts a `List<Classifier.Category>`. Construct a category with its ID, description and a list of sample strings. Omit the threshold argument to use the model default. The result record exposes `status()`, `category()`, `score()`, `probabilities()` and `unknownProbability()`. See [how the scores work](../API.md#get-a-score-for-every-category).

[Install and try the Java example](../../examples/java/)
