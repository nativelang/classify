# Sentiment analysis in C#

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

[Use example reviews and get a score for every category](Program.cs)

[Speed up startup between runs](../../docs/service.md).
