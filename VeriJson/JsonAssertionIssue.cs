using System.Text.Json;

namespace VeriJson;

public sealed record JsonAssertionIssue
{
    public string Issue { get; }
    public string Path { get; }

    private JsonAssertionIssue(string issue, string path)
    {
        Issue = issue;
        Path = path;
    }

    public static JsonAssertionIssue FromDifferentValues(
        JsonElement actual,
        JsonElement expected,
        string path
    )
    {
        return new JsonAssertionIssue(
            $"Expected {FormatValue(expected)} ({expected.ValueKind}) but got {FormatValue(actual)} ({actual.ValueKind})",
            path
        );
    }

    private static string FormatValue(JsonElement value)
    {
        return value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? ""
            : value.GetRawText();
    }

    public static JsonAssertionIssue FromDifferentArrayLengths(
        int expectedLength,
        int actualLength,
        string path
    )
    {
        return new JsonAssertionIssue(
            $"Expected array of length {expectedLength} but got {actualLength}",
            path
        );
    }

    public static JsonAssertionIssue FromMissingKey(string key, string objectPath)
    {
        return new JsonAssertionIssue($"key '{key}' was not found", objectPath);
    }

    public static JsonAssertionIssue FromExtraKey(string key, string objectPath)
    {
        return new JsonAssertionIssue($"extra key '{key}' was not expected", objectPath);
    }

    public static JsonAssertionIssue FromMissingArrayElement(
        JsonElement expectedElement,
        string path
    )
    {
        return new JsonAssertionIssue(
            $"Expected element {expectedElement.GetRawText()} ({expectedElement.ValueKind}) was not found in the array in any order",
            path
        );
    }

    public static JsonAssertionIssue FromUnexpectedKind(
        JsonElement actual,
        string expectedDescription,
        string? messagePrefix = null
    )
    {
        var prefix = messagePrefix ?? $"Expected {expectedDescription} but got";
        return new JsonAssertionIssue($"{prefix} {FormatValue(actual)} ({actual.ValueKind})", "$");
    }

    public static JsonAssertionIssue FromUnresolvedPath(string path)
    {
        return new JsonAssertionIssue($"No value found at path '{path}'", "$");
    }

    public static JsonAssertionIssue FromIssue(string issue)
    {
        return new JsonAssertionIssue(issue, "$");
    }
}
