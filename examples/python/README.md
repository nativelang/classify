# Sentiment analysis in Python

```sh
pip install nativelang-classify
```

```python
from nativelang_classify import classify

categories = ["positive", "negative", "neutral"]
category = classify("This is a terrible movie", categories)
# returns "negative"
print(category)
```

To see how each category scored, run the full example. It gives each category a description and two sample reviews. [Full example](sentiment.py)

[Speed up startup between runs](../../docs/service.md).
