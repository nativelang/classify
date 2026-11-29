<h1 id="classify-by-nativelang">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/logo-dark-mode.png">
    <img src="assets/logo-light-mode.png" width="201" height="76" alt="Classify by NativeLang">
  </picture>
</h1>

People can say the same thing in many ways. Classify turns their words into a category your code can act on. It runs on your computer, so your text stays there and there are no per-call fees.

```python
from nativelang_classify import classify

categories = ["positive", "negative", "neutral"]
classify("This is a terrible movie", categories)
# returns "negative"
```

**Could I do this with a local LLM?** Yes. Classify’s language packages download the model for you on first use (about 1.6 GB). You pass text and categories to a function and get back a label you can use in an `if` statement. Classify handles the prompting and interprets the model’s response.

<a id="examples"></a>

## Try it in your language

[Python](examples/python/) · [JavaScript / TypeScript](examples/node/) · [Java](examples/java/) · [C](examples/c/) · [C#](examples/csharp/) · [Go](examples/go/) · [Rust](examples/rust/)

[Check supported platforms](docs/platforms.md).

## Use Classify in your app

- Guide Classify with examples, compare scores across categories, and set a minimum score for a match. [Explore the API](docs/API.md).
- Speed up repeated calls with a [background service](docs/service.md) that keeps your model in memory between script runs.
