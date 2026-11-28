package main

import (
	"fmt"
	"log"

	"github.com/nativelang/classify/bindings/go"
)

func main() {
	categories := []classify.Category{
		{ID: "positive", Description: "The viewer liked the movie.",
			Examples: []string{"I loved it.", "I would watch it again."}},
		{ID: "negative", Description: "The viewer disliked the movie.",
			Examples: []string{"I hated it.", "What a waste of time."}},
		{ID: "neutral", Description: "The viewer describes the movie without an opinion.",
			Examples: []string{"It runs for two hours.", "The film is set in Paris."}},
	}
	text := "This is a terrible movie"
	minScore := 0.5
	result, err := classify.ClassifyDetailed(text, categories, &minScore)
	if err != nil {
		log.Fatal(err)
	}

	if result.Category != nil {
		fmt.Println(*result.Category)
		// returns "negative" for this review
	} else {
		fmt.Println("no match")
	}
	for id, score := range result.Probabilities {
		fmt.Println(id, score)
	}
	fmt.Println("no match", result.UnknownProbability)
}
