using System.Text.Json;

namespace VeriJson;

internal static class JsonAssertor
{
    internal static void Assert(
        string actual,
        string expected,
        JsonEquivalenceOptions options,
        string rootPath = "$"
    )
    {
        using var actualDocument = JsonDocument.Parse(actual);
        using var expectedDocument = JsonDocument.Parse(expected);

        var issues = Assert(
                actualDocument.RootElement,
                expectedDocument.RootElement,
                rootPath,
                options
            )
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
        var actualProperties = EnumerateProperties(actualObject, options);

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
                yield return JsonAssertionIssue.FromMissingKey(
                    expectedProperty.Name,
                    PropertyPath(path, expectedProperty.Name)
                );
            }
        }

        if (options.ExtraPropertiesForbidden)
        {
            var expectedProperties = EnumerateProperties(expectedObject, options);
            foreach (var actualProperty in actualObject.EnumerateObject())
            {
                if (!expectedProperties.ContainsKey(actualProperty.Name))
                {
                    yield return JsonAssertionIssue.FromExtraKey(
                        actualProperty.Name,
                        PropertyPath(path, actualProperty.Name)
                    );
                }
            }
        }
    }

    private static Dictionary<string, JsonElement> EnumerateProperties(
        JsonElement jsonObject,
        JsonEquivalenceOptions options
    )
    {
        var properties = new Dictionary<string, JsonElement>(
            options.KeyCaseInsensitive ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal
        );

        foreach (var property in jsonObject.EnumerateObject())
        {
            properties[property.Name] = property.Value;
        }

        return properties;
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

        if (options.ArrayOrderIgnored)
        {
            foreach (
                var issue in AssertArrayElementsUnordered(actualArray, expectedArray, path, options)
            )
            {
                yield return issue;
            }

            yield break;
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

    private static IEnumerable<JsonAssertionIssue> AssertArrayElementsUnordered(
        JsonElement actualArray,
        JsonElement expectedArray,
        string path,
        JsonEquivalenceOptions options
    )
    {
        var actualElements = actualArray.EnumerateArray().ToList();

        for (var i = 0; i < expectedArray.GetArrayLength(); i++)
        {
            var expectedElement = expectedArray[i];
            var matchIndex = actualElements.FindIndex(actual =>
                IsEquivalent(actual, expectedElement, options)
            );

            if (matchIndex < 0)
            {
                yield return JsonAssertionIssue.FromMissingArrayElement(
                    expectedElement,
                    $"{path}[{i}]"
                );
            }
            else
            {
                actualElements.RemoveAt(matchIndex);
            }
        }
    }

    private static bool IsEquivalent(
        JsonElement actual,
        JsonElement expected,
        JsonEquivalenceOptions options
    )
    {
        if (actual.ValueKind != expected.ValueKind)
        {
            return false;
        }

        switch (actual.ValueKind)
        {
            case JsonValueKind.Object:
                var actualProperties = EnumerateProperties(actual, options);
                return expected
                    .EnumerateObject()
                    .All(property =>
                        actualProperties.TryGetValue(property.Name, out var actualValue)
                        && IsEquivalent(actualValue, property.Value, options)
                    );
            case JsonValueKind.Array:
                var actualCount = actual.GetArrayLength();
                var expectedCount = expected.GetArrayLength();
                if (actualCount != expectedCount)
                {
                    return false;
                }

                if (options.ArrayOrderIgnored)
                {
                    var actualElements = actual.EnumerateArray().ToList();
                    return expected
                        .EnumerateArray()
                        .All(expectedElement =>
                            RemoveFirstMatch(actualElements, expectedElement, options)
                        );
                }

                for (var i = 0; i < actualCount; i++)
                {
                    if (!IsEquivalent(actual[i], expected[i], options))
                    {
                        return false;
                    }
                }

                return true;
            case JsonValueKind.String:
                return actual.GetString() == expected.GetString();
            case JsonValueKind.Number:
                return EqualsNumber(actual, expected, options);
            default:
                return true;
        }
    }

    private static bool RemoveFirstMatch(
        List<JsonElement> actualElements,
        JsonElement expectedElement,
        JsonEquivalenceOptions options
    )
    {
        var matchIndex = actualElements.FindIndex(actual =>
            IsEquivalent(actual, expectedElement, options)
        );
        if (matchIndex < 0)
        {
            return false;
        }

        actualElements.RemoveAt(matchIndex);
        return true;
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
