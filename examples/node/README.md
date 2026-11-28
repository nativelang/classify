# Sentiment analysis in JavaScript or TypeScript

```sh
npm install @nativelang/classify
```

```javascript
import { classify } from "@nativelang/classify";

const categories = ["positive", "negative", "neutral"];
const category = await classify("This is a terrible movie", categories);
// returns "negative"
console.log(category);
```

To see how each category scored, run the full example. It gives each category a description and two sample reviews. [JavaScript example](https://github.com/nativelang/classify/blob/main/examples/node/sentiment.mjs) · [TypeScript example](https://github.com/nativelang/classify/blob/main/examples/node/sentiment.mts)

[Speed up startup between runs](../../docs/service.md).
