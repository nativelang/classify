export type Category = string | {
  id: string;
  description: string;
  examples?: readonly string[];
};

export function classify(text: string, categories: readonly Category[]): Promise<string | null>;

export interface Classification {
  status: "matched" | "unknown";
  category: string | null;
  score: number | null;
  probabilities: Record<string, number>;
  unknownProbability: number;
}

export function classifyDetailed(text: string, categories: readonly Category[],
  settings?: {minScore?: number}): Promise<Classification>;
