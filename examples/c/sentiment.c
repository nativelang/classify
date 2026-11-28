#include <stdio.h>
#include "classify.h"

int main(int argc, char **argv) {
    if (argc != 2) {
        fprintf(stderr, "Usage: %s PATH/TO/profile.json\n", argv[0]);
        return 1;
    }

    const char *positive[] = {"I loved it.", "I would watch it again."};
    const char *negative[] = {"I hated it.", "What a waste of time."};
    const char *neutral[] = {"It runs for two hours.", "The film is set in Paris."};
    const classify_category categories[] = {
        {"positive", "The viewer liked the movie.", positive, 2},
        {"negative", "The viewer disliked the movie.", negative, 2},
        {"neutral", "The viewer describes the movie without an opinion.", neutral, 2}
    };

    char *error = NULL;
    classify_handle *model = classify_open(argv[1], &error);
    const double min_score = 0.5;
    classify_result result;
    const size_t count = sizeof categories / sizeof categories[0];
    int ok = model && classify_detailed(model, "This is a terrible movie", categories,
                                        count, &min_score, &result, &error);
    if (ok) {
        puts(result.category ? result.category : "no match");
        // prints "negative"
        for (size_t i = 0; i < count; ++i) {
            printf("%s: %.6f\n", categories[i].id, result.probabilities[i]);
        }
        printf("no match: %.6f\n", result.unknown_probability);
    } else {
        fprintf(stderr, "%s\n", error ? error : "Classification failed");
    }
    classify_free(error);
    classify_close(model);
    return ok ? 0 : 1;
}
