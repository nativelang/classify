<h1 id="classify-by-nativelang">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/logo-dark-mode.png">
    <img src="assets/logo-light-mode.png" width="201" height="76" alt="Classify by NativeLang">
  </picture>
</h1>

Classify helps your code act on text. You define the categories, and Classify picks the one that fits.

```python
from nativelang_classify import classify

categories = ["positive", "negative", "neutral"]
classify("This is a terrible movie", categories)
# returns "negative"
```

<a id="examples"></a>

## Try it in your language

[Python](examples/python/) · [JavaScript / TypeScript](examples/node/) · [Java](examples/java/) · [C](examples/c/) · [C#](examples/csharp/) · [Go](examples/go/) · [Rust](examples/rust/)

Classify downloads the language model it needs (about 1.6 GB) on first use. Classify runs locally, so your text stays on your computer. [Check supported platforms](docs/platforms.md).

## Use Classify in your app

- Guide Classify with examples, compare scores across categories, and set a minimum score for a match. [Explore the API](docs/API.md).
- Speed up repeated calls with a [background service](docs/service.md) that keeps your model in memory between script runs.
