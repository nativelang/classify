<h1 id="classify-by-nativelang">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/logo-dark-mode.png">
    <img src="assets/logo-light-mode.png" width="201" height="76" alt="Classify by NativeLang">
  </picture>
</h1>

Use Classify when your code needs to answer a question about a string. Give it the text and the possible answers your app cares about. Classify returns the answer that fits, or no match. It’s free and runs on your computer, so your text stays there.

<a id="examples"></a>
<a id="try-it-in-your-language"></a>

## Try Classify in Python

```sh
pip install nativelang-classify
```

```python
from nativelang_classify import classify

message = "I was charged twice for my order."

# Which team should handle it?
teams = ["billing", "shipping", "technical support"]
print(classify(message, teams))
# prints "billing"

# What kind of message is it?
message_types = ["complaint", "compliment", "question"]
print(classify(message, message_types))
# prints "complaint"

message = "The app crashes whenever I open it."
topics = ["app problem", "billing", "shipping"]
print(classify(message, topics))
# prints "app problem"

message = "Could we move our meeting to Friday?"
task_types = ["change a meeting", "urgent issue", "email follow-up", "other"]
task = classify(message, task_types)
print(task)
# prints "change a meeting"

if task == "change a meeting":
    meeting_intents = ["request to reschedule", "confirm meeting", "cancel meeting"]
    print(classify(message, meeting_intents))
    # prints "request to reschedule"
```

[Python](https://nativelang.ai/docs/?lang=py) · [JavaScript](https://nativelang.ai/docs/?lang=js) · [TypeScript](https://nativelang.ai/docs/?lang=ts) · [Java](https://nativelang.ai/docs/?lang=java) · [C#](https://nativelang.ai/docs/?lang=cs) · [Go](https://nativelang.ai/docs/?lang=go) · [Rust](https://nativelang.ai/docs/?lang=rs) · [C](https://nativelang.ai/docs/?lang=c)

<a id="use-classify-in-your-app"></a>

## Developer guides

- [Show Classify what belongs in each category](docs/API.md#choose-categories) with a few examples. You can also read each category’s score and decide when your app should accept a match.
- The first call downloads Compact, the small language model that reads your text. To see how a larger model handles your categories, [try Standard](docs/service.md#try-the-larger-model) with the same code.
- If your script runs often, [keep the model in memory between runs](docs/service.md#keep-the-model-ready-between-runs) to save several seconds on startup.
- [Check whether Classify runs on your computer](docs/platforms.md) or [see how long a request takes](docs/performance/README.md).
