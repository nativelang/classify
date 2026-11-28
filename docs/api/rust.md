# Rust API

`classify(text: &str, categories: &[&str]) -> std::io::Result<Option<String>>`

Pass the text and a slice of category names. A match returns `Ok(Some(name))`. If no category fits, the call succeeds with `Ok(None)`. A failure returns `Err`.

## Category descriptions and scores

`classify_detailed(text, &categories, min_score)` accepts a slice of `Category` with `id`, `description` and `examples`. Pass `Some(threshold)` or `None` for the default. The returned `io::Result<Classification>` holds `status`, `category`, `score`, `probabilities` and `unknown_probability`. The category and score are optional. See [how the scores work](../API.md#get-a-score-for-every-category).

[Install and try the Rust example](../../examples/rust/)
