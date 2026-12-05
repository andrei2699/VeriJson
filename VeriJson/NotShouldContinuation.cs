using System.Text.Json;

namespace VeriJson;

public sealed class NotShouldContinuation
{
    private readonly string _actual;

    internal NotShouldContinuation(string actual)
    {
        _actual = actual;
    }

    public void BeEquivalentTo(string expected)
    {
        try
        {
            JsonAssertor.Assert(_actual, expected, new JsonEquivalenceOptions());
        }
        catch (JsonAssertionException)
        {
            return;
        }

        Fail($"Did not expect the JSON to be equivalent to {expected}, but it was");
    }

    public void BeObject() => NotKind(JsonValueKind.Object, "an object");

    public void BeArray() => NotKind(JsonValueKind.Array, "an array");

    public void BeString() => NotKind(JsonValueKind.String, "a string");

    public void BeNumber() => NotKind(JsonValueKind.Number, "a number");

    public void BeBoolean()
    {
        using var document = JsonDocument.Parse(_actual);

        if (document.RootElement.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            Fail("Did not expect a boolean, but got one");
        }
    }

    public void BeNull() => NotKind(JsonValueKind.Null, "null");

    public void HaveCount(int expected)
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() == expected)
        {
            Fail($"Did not expect the array to have {expected} elements, but it did");
        }
    }

    public void HaveProperty(string key)
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty(key, out _))
        {
            Fail($"Did not expect key '{key}' to be present, but it was");
        }
    }

    public void HaveValueAtPath(string path, string expected)
    {
        using var document = JsonDocument.Parse(_actual);
        var root = document.RootElement;

        if (!JsonPath.TryResolve(root, path, out var actual))
        {
            return;
        }

        try
        {
            JsonAssertor.Assert(actual.GetRawText(), expected, new JsonEquivalenceOptions(), path);
        }
        catch (JsonAssertionException)
        {
            return;
        }

        Fail($"Did not expect the value at '{path}' to be {expected}, but it was");
    }

    private void NotKind(JsonValueKind unexpectedKind, string description)
    {
        using var document = JsonDocument.Parse(_actual);

        if (document.RootElement.ValueKind == unexpectedKind)
        {
            Fail($"Did not expect {description}, but got one");
        }
    }

    private static void Fail(string issue)
    {
        throw new JsonAssertionException([JsonAssertionIssue.FromIssue(issue)]);
    }
}
