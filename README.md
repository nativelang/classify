<h1 id="classify-by-nativelang">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/logo-dark-mode.png">
    <img src="assets/logo-light-mode.png" width="201" height="76" alt="Classify by NativeLang">
  </picture>
</h1>

People can say the same thing in many ways. Classify turns their words into a category your code can act on. Classify is free and runs on your computer, so your text stays there.

```python
from nativelang_classify import classify

categories = ["positive", "negative", "neutral"]
classify("This is a terrible movie", categories)
# returns "negative"
```

**Why use Classify?** Install the package and call `classify`. On first use, Classify downloads the model (about 1.6 GB) and runs it locally without a separate model server. It handles the prompt and returns a category your code can use.

<a id="examples"></a>

## Try it in your language

[Python](examples/python/) · [JavaScript / TypeScript](examples/node/) · [Java](examples/java/) · [C](examples/c/) · [C#](examples/csharp/) · [Go](examples/go/) · [Rust](examples/rust/)

[Check supported platforms](docs/platforms.md).

## Use Classify in your app

- Guide Classify with examples, compare scores across categories, and set a minimum score for a match. [Explore the API](docs/API.md).
- Speed up repeated calls with a [background service](docs/service.md) that keeps your model in memory between script runs.
