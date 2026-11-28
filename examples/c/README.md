# Classify a movie review in C

Call Classify with an open model and a JSON request. The [full example](classify.c) opens the model, gives each category two sample reviews, and prints the score for each category.

```c
const char *request =
    "{\"text\":\"This is a terrible movie\","
    "\"categories\":[\"positive\",\"negative\",\"neutral\"]}";
char *result = classify_infer(model, request, &error);
// returns JSON with "category":"negative"
classify_free(result);
```

[Download the model and build the example](BUILD.md)
