# Sentiment analysis in Go

```sh
go get github.com/nativelang/classify/bindings/go
```

```go
package main

import (
	"fmt"
	"log"

	"github.com/nativelang/classify/bindings/go"
)

func main() {
	categories := []string{"positive", "negative", "neutral"}
	label, err := classify.Classify("This is a terrible movie", categories)
	// returns "negative"
	if err != nil {
		log.Fatal(err)
	}
	if label != nil {
		fmt.Println(*label)
	}
}
```

[Use example reviews and get a score for every category](main.go)

[Speed up startup between runs](../../docs/service.md).
