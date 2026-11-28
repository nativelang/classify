# Classify API

Give Classify some text and 1–16 categories. Use the simple call for a category name, or the detailed call for the decision and a score for every category.

[Python](api/python.md) · [JavaScript / TypeScript](api/node.md) · [Java](api/java.md) · [C#](api/csharp.md) · [Go](api/go.md) · [Rust](api/rust.md) · [C](api/c.md) · [HTTP](api/http.md)

## Choose categories

Start with names that explain themselves, such as `positive`, `negative` and `neutral`. A name alone can be ambiguous when two categories use similar language. For example, “my package isn’t here” could mean a shipment is late, or it could mean the carrier marked it delivered and the doorstep is empty. A support team would investigate those cases differently.

Use a **description** to tell Classify where to draw that distinction. Use **examples** to show what a customer might actually say on either side of it. Give each category a stable **ID** so your app can route the result even if you change the wording later.

```python
from nativelang_classify import classify

categories = [
    {
        "id": "late",
        "description": "The parcel has not arrived by its promised delivery date.",
        "examples": [
            "Delivery was due on Friday. I am still waiting.",
            "The promised date passed and tracking still says in transit.",
        ],
    },
    {
        "id": "marked_delivered",
        "description": "Tracking says the parcel was delivered, but the customer cannot find it.",
        "examples": [
            "The tracking page says delivered. There is nothing at my door.",
            "I got a delivery confirmation, but the parcel is missing.",
        ],
    },
]

classify("Tracking says delivered this morning, but my doorstep is empty.", categories)
# returns "marked_delivered"
classify("It was supposed to arrive yesterday and I am still waiting.", categories)
# returns "late"
```

Both customers are missing a parcel. In the first message the carrier claims delivery. In the second the customer is still waiting past the promised date. Choose examples that show a difference your app cares about. They travel with this request and you can change them on the next call.

## Request fields

| Field | What to pass |
| --- | --- |
| `text` | A nonblank string containing the text you want to classify. |
| `categories` | A list of 1–16 categories with unique, case-sensitive IDs. A string supplies both the ID and the description. |
| `categories[].id` | For a category object, the nonblank string your app receives on a match. |
| `categories[].description` | For a category object, a required nonblank string explaining what belongs here. |
| `categories[].examples` | Optional list of nonblank strings. Each is an example of text **belonging to this category**. |
| `settings` | Optional object for HTTP and C requests. See [how to request scores](#get-a-score-for-every-category). |

All six language packages accept descriptions and examples in their detailed call. The references above give the types for your language. If a JSON request contains an unrecognized field or invalid value, Classify returns an error. [HTTP response codes](api/http.md#response-codes)

## Get a score for every category

Use scores when your app needs to show possible choices, for example when a support ticket needs a person to pick the right queue. In Python, use the same `categories` from the delivery example above.

```python
from nativelang_classify import classify_detailed

text = "Tracking says delivered this morning, but my doorstep is empty."
result = classify_detailed(text, categories, min_score=0.5)
result.category
# returns "marked_delivered"
result.probabilities["late"]
# score for a particular category
result.unknown_probability
# score for none of the above
```

All six packages return the decision (`status`, `category`, `score`), a map of every category ID to its probability, and the remaining probability for no match. The map is available even when `status` is `unknown`. The selected category’s score is empty in that case. Look up scores by ID.

In C, use [the detailed call](api/c.md#get-scores-and-use-examples) to read scores directly from the result. For a JSON request, set `settings.maxAlternatives` to the **number of categories you sent**. On a match, the winner’s score is in `score` and every other score is in `alternatives`. On an unknown result, all the category scores are in `alternatives`.

Here’s a complete request for the [HTTP endpoint](api/http.md) or the [C JSON function](api/c.md).

```json
{
  "text": "This is a terrible movie",
  "categories": ["positive", "negative", "neutral"],
  "settings": {"maxAlternatives": 3}
}
```

Example HTTP response (scores rounded):

```json
{
  "status": "matched",
  "category": "negative",
  "score": 0.983959,
  "alternatives": [
    {"category": "neutral", "score": 0.000565},
    {"category": "positive", "score": 0.000129}
  ],
  "source": "self_hosted"
}
```

## Read a JSON result

| Field | Meaning |
| --- | --- |
| `status` | `matched` if Classify chose a category, or `unknown` if it couldn’t choose one confidently. Both are successful requests. |
| `category` | The selected ID, or `null` for an unknown result. |
| `score` | The selected category’s score from 0 to 1, or `null` for an unknown result. |
| `alternatives` | Present when `maxAlternatives` is positive. Each entry has a `category` ID and a `score`. Entries are sorted from highest score to lowest. |
| `source` | `self_hosted` for the HTTP server or `local` for the C library. |

The model also scores the possibility that none of the supplied categories fits. That’s why the scores for your categories can add up to less than 1. A score measures the model’s preference for this request. For example, a score of 0.9 by itself doesn’t establish 90% accuracy on your tickets.

## Control when Classify returns a match

Use `settings.minScore` to set the minimum acceptable score, between 0 and 1 inclusive. If you omit it, Classify uses the model’s threshold. To win, a category must meet the threshold and score strictly higher than every other category and the model’s no-match option. A tie for first place produces `unknown`. Reordering the categories preserves the decision.

`settings.maxAlternatives` accepts a nonnegative integer and defaults to 0. Asking for more suggestions changes only the information returned. If you ask for more than are available, you get all of them.
