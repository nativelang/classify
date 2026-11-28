<h1 id="classify-by-nativelang">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/logo-dark-mode.png">
    <img src="assets/logo-light-mode.png" width="201" height="76" alt="Classify by NativeLang">
  </picture>
</h1>

Give Classify some text and the categories your app uses. It returns the category that fits, or no match.

```python
from nativelang_classify import classify

categories = ["positive", "negative", "neutral"]
category = classify("This is a terrible movie", categories)
# returns "negative"
```

<a id="examples"></a>

## Try it in your language

[Python](examples/python/) · [JavaScript / TypeScript](examples/node/) · [Java](examples/java/) · [C#](examples/csharp/) · [Go](examples/go/) · [Rust](examples/rust/)

The first call downloads the model (about 1.6 GB). After that, Classify works offline. Your text stays on your computer.

[Define categories and read their scores](docs/API.md) · [Supported platforms](docs/platforms.md) · [Speed up startup](docs/service.md)

To call Classify over HTTP, [start a local server](self-hosting/README.md). To embed it in a C program, [build the C example](examples/c/).
