# Sentiment analysis in C

With the model open, pass the review and an array of category names to `classify_label`.

```c
const char *categories[] = {"positive", "negative", "neutral"};
const char *label = classify_label(model, "This is a terrible movie", categories, 3, &error);
// returns "negative"
```

The label points to the matching string in your array. [Build the full example](BUILD.md) to give each category two sample reviews and print a score for each one. [C source](sentiment.c)
