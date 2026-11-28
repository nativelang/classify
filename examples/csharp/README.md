# Classify a movie review in C#

```sh
dotnet add package NativeLang.Classify
```

```csharp
using System;
using NativeLang.Classify;

using var model = new Classifier();
string? category = model.Classify(
    "This is a terrible movie", "positive", "negative", "neutral");
// returns "negative"
Console.WriteLine(category);
```

To see how each category scored, run the full example. It gives each category a description and two sample reviews. [Full example](Program.cs)

[Speed up startup between runs](../../docs/service.md).
