use classify::{classify_detailed, Category};

fn main() -> std::io::Result<()> {
    let categories = [
        Category {
            id: "positive",
            description: "The viewer liked the movie.",
            examples: &["I loved it.", "I would watch it again."],
        },
        Category {
            id: "negative",
            description: "The viewer disliked the movie.",
            examples: &["I hated it.", "What a waste of time."],
        },
        Category {
            id: "neutral",
            description: "The viewer describes the movie without an opinion.",
            examples: &["It runs for two hours.", "The film is set in Paris."],
        },
    ];
    let text = "This is a terrible movie";
    let result = classify_detailed(text, &categories, Some(0.5))?;

    println!("{}", result.category.as_deref().unwrap_or("no match"));
    // returns "negative" for this review
    for (id, score) in &result.probabilities {
        println!("{id} {score}");
    }
    println!("no match {}", result.unknown_probability);
    Ok(())
}
