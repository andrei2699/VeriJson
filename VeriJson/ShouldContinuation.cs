using System.Text.Json;

namespace VeriJson;

public sealed class ShouldContinuation
{
    private readonly string _actual;

    internal ShouldContinuation(string actual)
    {
        _actual = actual;
    }

    public NotShouldContinuation Not => new(_actual);

    public void BeEquivalentTo(string expected)
    {
        BeEquivalentTo(expected, _ => { });
    }

    public void BeEquivalentTo(string expected, Action<JsonEquivalenceOptions> configure)
    {
        var options = new JsonEquivalenceOptions();
        configure(options);
        JsonAssertor.Assert(_actual, expected, options);
    }

    public void BeObject() => AssertKind(JsonValueKind.Object, "an object");

    public void BeArray() => AssertKind(JsonValueKind.Array, "an array");

    public void BeString() => AssertKind(JsonValueKind.String, "a string");

    public void BeNumber() => AssertKind(JsonValueKind.Number, "a number");

    public void BeBoolean() =>
        AssertKind(actual => actual is JsonValueKind.True or JsonValueKind.False, "a boolean");

    public void BeNull() =>
        AssertKind(actual => actual == JsonValueKind.Null, "null", "Expected null but got");

    public void NotBeNull()
    {
        using var document = JsonDocument.Parse(_actual);

        if (document.RootElement.ValueKind == JsonValueKind.Null)
        {
            Fail(JsonAssertionIssue.FromIssue("Expected a value but got null"));
        }
    }

    public void HaveCount(int expected)
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Array)
        {
            Fail(JsonAssertionIssue.FromUnexpectedKind(root, "an array"));
        }

        var actualCount = root.GetArrayLength();
        if (actualCount != expected)
        {
            Fail(JsonAssertionIssue.FromDifferentArrayLengths(expected, actualCount, "$"));
        }
    }

    public void HaveProperty(string key)
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object)
        {
            Fail(JsonAssertionIssue.FromUnexpectedKind(root, "an object"));
        }

        if (!root.TryGetProperty(key, out _))
        {
            Fail(JsonAssertionIssue.FromMissingKey(key, "$"));
        }
    }

    public void HaveValueAtPath(string path, string expected)
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        if (!JsonPath.TryResolve(root, path, out var actual))
        {
            Fail(JsonAssertionIssue.FromUnresolvedPath(path));
        }

        JsonAssertor.Assert(actual.GetRawText(), expected, new JsonEquivalenceOptions(), path);
    }

    private void AssertKind(
        Func<JsonValueKind, bool> matches,
        string description,
        string? messagePrefix = null
    )
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        if (!matches(root.ValueKind))
        {
            Fail(JsonAssertionIssue.FromUnexpectedKind(root, description, messagePrefix));
        }
    }

    private void AssertKind(JsonValueKind expected, string description)
    {
        AssertKind(kind => kind == expected, description);
    }

    private static void Fail(JsonAssertionIssue issue)
    {
        throw new JsonAssertionException([issue]);
    }
}
