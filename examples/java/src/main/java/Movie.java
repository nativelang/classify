import io.nativelang.classify.Classifier;
import io.nativelang.classify.Classifier.Category;
import java.util.List;

public class Movie {
    public static void main(String[] args) throws Exception {
        var categories = List.of(
            new Category("positive", "The viewer liked the movie.",
                List.of("I loved it.", "I would watch it again.")),
            new Category("negative", "The viewer disliked the movie.",
                List.of("I hated it.", "What a waste of time.")),
            new Category("neutral", "The viewer describes the movie without an opinion.",
                List.of("It runs for two hours.", "The film is set in Paris."))
        );
        String text = "This is a terrible movie";
        try (var model = new Classifier()) {
            var result = model.classifyDetailed(text, categories, 0.5);
            System.out.println(result.category() == null ? "no match" : result.category());
            // returns "negative" for this review
            result.probabilities().forEach((id, score) -> System.out.println(id + " " + score));
            System.out.println("no match " + result.unknownProbability());
        }
    }
}
