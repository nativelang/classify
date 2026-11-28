import { classifyDetailed } from "@nativelang/classify";

import type { Category } from "@nativelang/classify";

const categories: Category[] = [
  { id: "positive", description: "The viewer liked the movie.",
    examples: ["I loved it.", "I would watch it again."] },
  { id: "negative", description: "The viewer disliked the movie.",
    examples: ["I hated it.", "What a waste of time."] },
  { id: "neutral", description: "The viewer describes the movie without an opinion.",
    examples: ["It runs for two hours.", "The film is set in Paris."] },
];
const text = "This is a terrible movie";
const result = await classifyDetailed(text, categories, { minScore: 0.5 });

console.log(result.category ?? "no match");
// returns "negative" for this review
for (const [id, score] of Object.entries(result.probabilities)) {
  console.log(id, score);
}
console.log("no match", result.unknownProbability);
