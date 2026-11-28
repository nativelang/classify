# Sentiment analysis in Java

Add Classify under `<dependencies>` in your Maven `pom.xml`.

```xml
<dependency>
  <groupId>io.github.nativelang</groupId>
  <artifactId>classify</artifactId>
  <version>0.4.0</version>
</dependency>
```

```java
import io.nativelang.classify.Classifier;

public class Sentiment {
    public static void main(String[] args) throws Exception {
        try (var model = new Classifier()) {
            String category = model.classify(
                "This is a terrible movie", "positive", "negative", "neutral");
            // returns "negative"
            System.out.println(category);
        }
    }
}
```

To see how each category scored, run the full example. It gives each category a description and two sample reviews. [Full example](src/main/java/Sentiment.java)

[Speed up startup between runs](../../docs/service.md).
