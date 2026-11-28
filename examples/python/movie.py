from nativelang_classify import classify_detailed

categories = [
    {
        "id": "positive",
        "description": "The viewer liked the movie.",
        "examples": ["I loved it.", "I would watch it again."],
    },
    {
        "id": "negative",
        "description": "The viewer disliked the movie.",
        "examples": ["I hated it.", "What a waste of time."],
    },
    {
        "id": "neutral",
        "description": "The viewer describes the movie without an opinion.",
        "examples": ["It runs for two hours.", "The film is set in Paris."],
    },
]
text = "This is a terrible movie"
result = classify_detailed(text, categories, min_score=0.5)

print(result.category or "no match")
# returns "negative" for this review
for name, score in result.probabilities.items():
    print(name, score)
print("no match", result.unknown_probability)
