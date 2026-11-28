# Classify a movie review in Rust

```sh
cargo add nativelang-classify
```

```rust
use classify::classify;

fn main() -> std::io::Result<()> {
    let categories = ["positive", "negative", "neutral"];
    let label = classify("This is a terrible movie", &categories)?;
    // returns "negative"
    if let Some(label) = label {
        println!("{label}");
    }
    Ok(())
}
```

To see how each category scored, run the full example. It gives each category a description and two sample reviews. [Full Rust example](https://github.com/nativelang/classify/blob/main/examples/rust/src/main.rs)

[Speed up startup between runs](https://github.com/nativelang/classify/blob/main/docs/service.md).
