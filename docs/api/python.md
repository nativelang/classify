# Python API

`classify(text, categories) -> Optional[str]`

Pass a string and a list of categories. Each category can be a name or a [description with an ID](../API.md#choose-categories). The function returns the selected name or ID, or `None` if there’s no match.

An invalid classification request raises `ValueError`. A failure while classifying raises `RuntimeError`. Python releases its Classify process when your program exits. To release it sooner, call `nativelang_classify.close()`.

## Category descriptions and scores

`classify_detailed(text, categories, *, min_score=None)` returns a `Classification`. Read `result.category`, `result.score`, `result.status`, `result.probabilities[id]` and `result.unknown_probability`. See [how the scores work](../API.md#get-a-score-for-every-category).

[Install and try the Python example](../../examples/python/)
