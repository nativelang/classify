using System;
using NativeLang.Classify;

Category[] categories = [
    new("positive", "The viewer liked the movie.",
        "I loved it.", "I would watch it again."),
    new("negative", "The viewer disliked the movie.",
        "I hated it.", "What a waste of time."),
    new("neutral", "The viewer describes the movie without an opinion.",
        "It runs for two hours.", "The film is set in Paris."),
];
string text = "This is a terrible movie";
using var model = new Classifier();
var result = model.ClassifyDetailed(text, categories, minScore: 0.5);

Console.WriteLine(result.Category ?? "no match");
// returns "negative" for this review
foreach (var (id, score) in result.Probabilities)
    Console.WriteLine($"{id} {score}");
Console.WriteLine($"no match {result.UnknownProbability}");
