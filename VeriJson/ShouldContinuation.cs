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

    public void BeTrue() =>
        AssertKind(actual => actual == JsonValueKind.True, "true", "Expected true but got");

    public void BeFalse() =>
        AssertKind(actual => actual == JsonValueKind.False, "false", "Expected false but got");

    public void BeEmpty()
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        var issue = root.ValueKind switch
        {
            JsonValueKind.String when root.GetString()!.Length != 0 => JsonAssertionIssue.FromIssue(
                $"Expected an empty string but got one of length {root.GetString()!.Length}"
            ),
            JsonValueKind.Array when root.GetArrayLength() != 0 => JsonAssertionIssue.FromIssue(
                $"Expected an empty array but got one with {root.GetArrayLength()} elements"
            ),
            JsonValueKind.Object when root.EnumerateObject().Any() => JsonAssertionIssue.FromIssue(
                "Expected an empty object but got one with properties"
            ),
            JsonValueKind.String or JsonValueKind.Array or JsonValueKind.Object => null,
            _ => JsonAssertionIssue.FromUnexpectedKind(root, "an empty string, array or object"),
        };

        if (issue is not null)
        {
            Fail(issue);
        }
    }

    public void BeNullOrEmpty()
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        var isNullOrEmpty = root.ValueKind switch
        {
            JsonValueKind.Null => true,
            JsonValueKind.String => root.GetString()!.Length == 0,
            JsonValueKind.Array => root.GetArrayLength() == 0,
            JsonValueKind.Object => !root.EnumerateObject().Any(),
            _ => false,
        };

        if (!isNullOrEmpty)
        {
            Fail(
                JsonAssertionIssue.FromUnexpectedKind(
                    root,
                    "null or an empty string, array or object"
                )
            );
        }
    }

    public void BeGreaterThan(double boundary) =>
        CompareNumber(boundary, (value, limit) => value > limit, "greater than");

    public void BeGreaterThanOrEqualTo(double boundary) =>
        CompareNumber(boundary, (value, limit) => value >= limit, "greater than or equal to");

    public void BeLessThan(double boundary) =>
        CompareNumber(boundary, (value, limit) => value < limit, "less than");

    public void BeLessThanOrEqualTo(double boundary) =>
        CompareNumber(boundary, (value, limit) => value <= limit, "less than or equal to");

    private void CompareNumber(
        double boundary,
        Func<double, double, bool> comparison,
        string description
    )
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Number)
        {
            Fail(JsonAssertionIssue.FromUnexpectedKind(root, "a number"));
        }

        var value = root.GetDouble();
        if (!comparison(value, boundary))
        {
            Fail(
                JsonAssertionIssue.FromIssue(
                    $"Expected a number {description} {boundary} but got {value}"
                )
            );
        }
    }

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
