using System.Text;
using System.Text.Json;

namespace VeriJson.Tests;

public class EdgeCasesTests
{
    private static string DeeplyNested(int depth, string leaf = "1")
    {
        var builder = new StringBuilder(leaf);
        for (var i = 0; i < depth; i++)
        {
            builder.Insert(0, "{\"a\":").Append('}');
        }

        return builder.ToString();
    }

    [Fact]
    public void DeeplyNestedJson_WithinParserMaxDepth_ShouldBeEquivalent()
    {
        var json = DeeplyNested(60);

        json.Should().BeEquivalentTo(json);
    }

    [Fact]
    public void DeeplyNestedJson_BeyondParserMaxDepth_ShouldThrowJsonException()
    {
        var json = DeeplyNested(100);

        Assert.ThrowsAny<JsonException>(() => json.Should().BeEquivalentTo(json));
    }

    [Fact]
    public void DuplicateKeys_LastValueWins()
    {
        // System.Text.Json keeps the last occurrence of a duplicated property
        "{\"key\": 1, \"key\": 2}".Should().BeEquivalentTo("{\"key\": 2}");
    }

    [Fact]
    public void DuplicateKeys_FirstValueIsIgnored()
    {
        Assert.Throws<JsonAssertionException>(() =>
            "{\"key\": 1, \"key\": 2}".Should().BeEquivalentTo("{\"key\": 1}")
        );
    }

    [Theory]
    [InlineData("\"é\"", "\"\\u00e9\"")]
    [InlineData("\"a\\\"b\"", "\"\\u0061\\u0022\\u0062\"")]
    [InlineData("\"\\u0041\"", "\"A\"")]
    public void DifferentEscapesOfSameString_ShouldBeEquivalent(string actual, string expected)
    {
        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void EmptyPropertyName_ShouldBeMatched()
    {
        "{\"\": 1}".Should().BeEquivalentTo("{\"\": 1}");
        Assert.Throws<JsonAssertionException>(() =>
            "{\"\": 1}".Should().BeEquivalentTo("{\"\": 2}")
        );
    }

    [Fact]
    public void PathWithDottedPropertyName_ReportsTheDottedKey()
    {
        // a property literally named "a.b" produces a path with an extra dot
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "{\"a.b\": 1}".Should().BeEquivalentTo("{\"a.b\": 2}")
        );

        Assert.Equal("Expected 2 (Number) but got 1 (Number) at $.a.b", exception.Message);
    }

    [Fact]
    public void LargeArray_ShouldBeEquivalent()
    {
        var numbers = Enumerable.Range(1, 10_000).ToList();
        var actual = $"[{string.Join(",", numbers)}]";

        actual.Should().BeEquivalentTo(actual);
    }

    [Fact]
    public void HaveValueAtPath_WithDottedProperty_UsesBracketsForArrays()
    {
        var json = "{\"items\": [1, 2, 3]}";

        json.Should().HaveValueAtPath("$.items[1]", "2");
    }

    [Fact]
    public void NumbersAtDoubleLimits_CompareByValue()
    {
        "{\"max\": 1.7976931348623157e308}"
            .Should()
            .BeEquivalentTo("{\"max\": 1.7976931348623157E+308}");
    }
}
