# C API

Open the model once with `classify_open(path_to_profile_json, &error)`. Pass the returned handle and a UTF-8 [JSON request](../API.md#choose-categories) to `classify_infer(model, request_json, &error)`. The model runs inside your application.

On success, `classify_infer` returns a [JSON result](../API.md#read-a-json-result). A result with `"status":"unknown"` means no category matched. If opening the model or classifying fails, the function returns `NULL`. Read the error string for the reason.

Free each returned result or error string with `classify_free`. When you’re finished with the model, call `classify_close`.

[Build and run the C example](../../examples/c/BUILD.md)
