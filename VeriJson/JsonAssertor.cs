using System.Text.Json;

namespace VeriJson;

internal static class JsonAssertor
{
    internal static void Assert(string actual, string expected, JsonEquivalenceOptions options)
    {
        using var actualDocument = JsonDocument.Parse(actual);
        using var expectedDocument = JsonDocument.Parse(expected);

        var issues = Assert(actualDocument.RootElement, expectedDocument.RootElement, "$", options)
            .ToList();
        if (issues.Count != 0)
        {
            throw new JsonAssertionException(issues);
        }
    }

    private static IEnumerable<JsonAssertionIssue> Assert(
        JsonElement actual,
        JsonElement expected,
        string path,
        JsonEquivalenceOptions options
    )
    {
        if (actual.ValueKind != expected.ValueKind)
        {
            yield return JsonAssertionIssue.FromDifferentValues(actual, expected, path);
            yield break;
        }

        switch (actual.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var issue in AssertObjectElements(actual, expected, path, options))
                {
                    yield return issue;
                }

                break;
            case JsonValueKind.Array:
                foreach (var issue in AssertArrayElements(actual, expected, path, options))
                {
                    yield return issue;
                }

                break;
            case JsonValueKind.String:
                if (actual.GetString() != expected.GetString())
                {
                    yield return JsonAssertionIssue.FromDifferentValues(actual, expected, path);
                }

                break;
            case JsonValueKind.Number:
                if (!EqualsNumber(actual, expected, options))
                {
                    yield return JsonAssertionIssue.FromDifferentValues(actual, expected, path);
                }

                break;
        }
    }

    private static IEnumerable<JsonAssertionIssue> AssertObjectElements(
        JsonElement actualObject,
        JsonElement expectedObject,
        string path,
        JsonEquivalenceOptions options
    )
    {
        var actualProperties = actualObject
            .EnumerateObject()
            .ToDictionary(property => property.Name, property => property.Value);

        foreach (var expectedProperty in expectedObject.EnumerateObject())
        {
            if (actualProperties.TryGetValue(expectedProperty.Name, out var actualValue))
            {
                foreach (
                    var issue in Assert(
                        actualValue,
                        expectedProperty.Value,
                        PropertyPath(path, expectedProperty.Name),
                        options
                    )
                )
                {
                    yield return issue;
                }
            }
            else
            {
                yield return JsonAssertionIssue.FromMissingKey(expectedProperty.Name, path);
            }
        }
    }

    private static IEnumerable<JsonAssertionIssue> AssertArrayElements(
        JsonElement actualArray,
        JsonElement expectedArray,
        string path,
        JsonEquivalenceOptions options
    )
    {
        var actualCount = actualArray.GetArrayLength();
        var expectedCount = expectedArray.GetArrayLength();

        if (actualCount != expectedCount)
        {
            yield return JsonAssertionIssue.FromDifferentArrayLengths(
                expectedCount,
                actualCount,
                path
            );
        }

        var commonCount = Math.Min(actualCount, expectedCount);
        for (var i = 0; i < commonCount; i++)
        {
            foreach (var issue in Assert(actualArray[i], expectedArray[i], $"{path}[{i}]", options))
            {
                yield return issue;
            }
        }
    }

    private static bool EqualsNumber(
        JsonElement actual,
        JsonElement expected,
        JsonEquivalenceOptions options
    )
    {
        return options.NumericComparison switch
        {
            NumericComparisonMode.StrictNotation => actual.GetRawText() == expected.GetRawText(),
            NumericComparisonMode.Tolerance => Math.Abs(actual.GetDouble() - expected.GetDouble())
                <= options.NumericTolerance,
            _ => actual.GetDouble().Equals(expected.GetDouble()),
        };
    }

    private static string PropertyPath(string path, string propertyName)
    {
        return path == "$" ? $"$.{propertyName}" : $"{path}.{propertyName}";
    }
}
