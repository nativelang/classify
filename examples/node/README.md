# Sentiment analysis in JavaScript or TypeScript

```sh
npm install @nativelang/classify
```

```javascript
import { classify } from "@nativelang/classify";

const categories = ["positive", "negative", "neutral"];
await classify("This is a terrible movie", categories);
// returns "negative"
```

Use example reviews and get a score for every category in [JavaScript](https://github.com/nativelang/classify/blob/main/examples/node/sentiment.mjs) or [TypeScript](https://github.com/nativelang/classify/blob/main/examples/node/sentiment.mts)

[Speed up startup between runs](../../docs/service.md).
