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

[Python](examples/python/) · [JavaScript / TypeScript](examples/node/) · [Java](examples/java/) · [C#](examples/csharp/) · [Go](examples/go/) · [Rust](examples/rust/)

The first call downloads the model (about 1.6 GB). After that, Classify works offline. Your text stays on your computer. [Check supported platforms](docs/platforms.md).

## Use Classify in your app

- [Define categories and read their scores](docs/API.md). See how sample messages help a support app distinguish a late delivery from a missing parcel.
- [Try the local API with curl](examples/api/). Start the server, send a review, and see the JSON your app receives.
- [Embed Classify in C](examples/c/). Run the model inside your own process.
- [Speed up repeated calls](docs/service.md). Keep the model in memory when a script runs more than once.
