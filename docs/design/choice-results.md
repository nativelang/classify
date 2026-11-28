# Decision-model interoperability

The [detailed classification call](../API.md#get-a-score-for-every-category) returns one decision and scores for every category. This note describes how those values relate to a decision-model choice.

## Detailed result

Python exposes `classify_detailed(text, categories, *, min_score=None)`. Each package has an equivalent call with its own result type. The packages ask the runtime for all alternatives and collect them by ID. The remaining probability, rounded to zero at the lower bound, belongs to the no-match option. HTTP and C expose the winner and ranked alternatives directly.

For example, a JavaScript result can contain these values (illustrative).

```json
{
  "status": "matched",
  "category": "marked_delivered",
  "score": 0.91,
  "probabilities": {"late": 0.06, "marked_delivered": 0.91},
  "unknownProbability": 0.03
}
```

- `probabilities` contains every supplied category ID exactly once, including entries with a zero score. Look up an ID by key. Object order has no meaning.
- `unknownProbability` is the model’s own score for none of the above. It lives outside the map so callers can use any valid category ID, even `"unknown"`.
- All values are finite and between 0 and 1. The unrounded category probabilities plus `unknownProbability` sum to 1 within floating-point rounding. All scores come from one inference pass.
- On a match, `score` equals `probabilities[category]`. If the caller raises `minScore` to 0.95 in the example above, `status` becomes `unknown` and both `category` and `score` become `null`. The two category probabilities and `unknownProbability` stay exactly the same.
- Ties and a winning no-match option use the existing decision rules. `maxAlternatives` can still limit the ranked suggestions independently of the full probability map. Existing HTTP and C requests keep their response shape by default. Invalid input uses the existing error path.

## Interoperability with decision models

A named option and a probability per option are useful across choice APIs. The draft Decision Model Protocol (DMP) uses a `choice` and a map called `probabilities`, with a distribution over exactly the options the caller supplied. Classify also allows the model to decline every option. [DMP choice contract](https://decisionmodelprotocol.io/docs/reference/http)

For a caller adapting a **matched** result to a DMP choice, map `category` to `choice` and divide each category probability by the sum over the supplied categories. This answers “given that one of my categories fits, which one?” A DMP adapter can define its required `confidence` as the conditional probability of that choice and document that formula. Keep the raw Classify result for callers who need the chance that none fits.

For an **unknown** result, return the no-match outcome to the calling app before creating a DMP answer. DMP requires a winning option. Silently assigning the highest-scoring category could route a ticket that Classify explicitly declined. A full DMP request envelope and multi-question calls would need a separate adapter.
