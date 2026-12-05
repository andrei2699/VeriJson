using System.Text.Json;

namespace VeriJson.Tests;

public class NegationTests
{
    [Fact]
    public void NotBeEquivalentTo_WithDifferentJson_ShouldPass()
    {
        "{\"key\": 1}".Should().Not.BeEquivalentTo("{\"key\": 2}");
    }

    [Fact]
    public void NotBeEquivalentTo_WithEquivalentJson_ShouldThrowException()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "{\"key\": 1}".Should().Not.BeEquivalentTo("{\"key\": 1.0}")
        );

        Assert.Equal(
            "Did not expect the JSON to be equivalent to {\"key\": 1.0}, but it was",
            exception.Message
        );
    }

    [Fact]
    public void NotBeEquivalentTo_WithSubset_ShouldThrowException()
    {
        // subset matching applies: extra properties in actual are ignored
        Assert.Throws<JsonAssertionException>(() =>
            "{\"key\": 1, \"extra\": 2}".Should().Not.BeEquivalentTo("{\"key\": 1}")
        );
    }

    [Fact]
    public void NotBeEquivalentTo_WithInvalidJson_ShouldThrowJsonException()
    {
        Assert.ThrowsAny<JsonException>(() => "{".Should().Not.BeEquivalentTo("{\"key\": 1}"));
    }

    [Theory]
    [InlineData("{}", "an object")]
    [InlineData("[]", "an array")]
    [InlineData("\"x\"", "a string")]
    [InlineData("1", "a number")]
    [InlineData("null", "null")]
    public void NotBeKind_WithMatchingKind_ShouldThrowException(string json, string description)
    {
        Action assert = json switch
        {
            "{}" => () => json.Should().Not.BeObject(),
            "[]" => () => json.Should().Not.BeArray(),
            "\"x\"" => () => json.Should().Not.BeString(),
            "1" => () => json.Should().Not.BeNumber(),
            _ => () => json.Should().Not.BeNull(),
        };

        var exception = Assert.Throws<JsonAssertionException>(assert);
        Assert.Equal($"Did not expect {description}, but got one", exception.Message);
    }

    [Fact]
    public void NotBeKind_WithDifferentKind_ShouldPass()
    {
        "1".Should().Not.BeObject();
        "1".Should().Not.BeArray();
        "1".Should().Not.BeString();
        "1".Should().Not.BeNull();
        "{}".Should().Not.BeNumber();
        "\"x\"".Should().Not.BeBoolean();
    }

    [Fact]
    public void NotBeBoolean_WithBoolean_ShouldThrowException()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "true".Should().Not.BeBoolean()
        );

        Assert.Equal("Did not expect a boolean, but got one", exception.Message);
    }

    [Fact]
    public void NotBeNull_WithNull_ShouldThrowException()
    {
        var exception = Assert.Throws<JsonAssertionException>(() => "null".Should().Not.BeNull());

        Assert.Equal("Did not expect null, but got one", exception.Message);
    }

    [Fact]
    public void NotHaveCount_WithDifferentCount_ShouldPass()
    {
        "[1, 2]".Should().Not.HaveCount(3);
    }

    [Fact]
    public void NotHaveCount_WithMatchingCount_ShouldThrowException()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "[1, 2]".Should().Not.HaveCount(2)
        );

        Assert.Equal("Did not expect the array to have 2 elements, but it did", exception.Message);
    }

    [Fact]
    public void NotHaveCount_WithNonArray_ShouldPass()
    {
        "{}".Should().Not.HaveCount(2);
    }

    [Fact]
    public void NotHaveProperty_WithMissingKey_ShouldPass()
    {
        "{\"other\": 1}".Should().Not.HaveProperty("key");
    }

    [Fact]
    public void NotHaveProperty_WithPresentKey_ShouldThrowException()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "{\"key\": 1}".Should().Not.HaveProperty("key")
        );

        Assert.Equal("Did not expect key 'key' to be present, but it was", exception.Message);
    }

    [Fact]
    public void NotHaveProperty_WithNonObject_ShouldPass()
    {
        "[1, 2]".Should().Not.HaveProperty("key");
    }

    [Fact]
    public void NotHaveValueAtPath_WithDifferentValue_ShouldPass()
    {
        "{\"data\": {\"name\": \"x\"}}".Should().Not.HaveValueAtPath("$.data.name", "\"y\"");
    }

    [Fact]
    public void NotHaveValueAtPath_WithMissingPath_ShouldPass()
    {
        "{}".Should().Not.HaveValueAtPath("$.data.name", "\"x\"");
    }

    [Fact]
    public void NotHaveValueAtPath_WithMatchingValue_ShouldThrowException()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "{\"data\": {\"name\": \"x\"}}".Should().Not.HaveValueAtPath("$.data.name", "\"x\"")
        );

        Assert.Equal(
            "Did not expect the value at '$.data.name' to be \"x\", but it was",
            exception.Message
        );
    }
}
