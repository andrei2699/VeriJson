namespace VeriJson.Tests;

public class NumericComparisonTests
{
    [Theory]
    [InlineData("{\"key\": 2}", "{\"key\": 2.0}")]
    [InlineData("{\"key\": 2.0}", "{\"key\": 2}")]
    [InlineData("[2]", "[2.0]")]
    [InlineData("{\"key\": 1e3}", "{\"key\": 1000}")]
    [InlineData("{\"key\": 1E3}", "{\"key\": 1000}")]
    [InlineData("{\"key\": 0.1}", "{\"key\": 1e-1}")]
    [InlineData("{\"key\": 9007199254740993}", "{\"key\": 9007199254740993.0}")]
    [InlineData(
        "{\"key\": 12345678901234567890123456789}",
        "{\"key\": 12345678901234567890123456789.0}"
    )]
    [InlineData("{\"key\": -0.0}", "{\"key\": 0.0}")]
    public void NumericallyEqualNumbersOfDifferentNotations_ShouldBeEquivalent(
        string actual,
        string expected
    )
    {
        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void LargeIntegerValues_ShouldBeEquivalentToThemselves()
    {
        var json = "{\"id\": 123456789012345678901234567890, \"count\": 1e300}";
        json.Should().BeEquivalentTo(json);
    }

    [Fact]
    public void ExponentNotation_ShouldBeEquivalentToThemselves()
    {
        var json = "[1e-10, 5.5e+2, 2E-3]";
        json.Should().BeEquivalentTo(json);
    }

    [Theory]
    [InlineData("{\"key\": 1e3}", "{\"key\": 1001}")]
    [InlineData("{\"key\": 2}", "{\"key\": 2.5}")]
    [InlineData("{\"key\": 0.3}", "{\"key\": 0.30000000000000004}")]
    public void NumericallyDifferentNumbers_ShouldThrowException(string actual, string expected)
    {
        Assert.Throws<JsonAssertionException>(() => actual.Should().BeEquivalentTo(expected));
    }

    [Fact]
    public void LargeNumbersBeyondDoublePrecision_CompareAsDoubleLikeOtherLibraries()
    {
        // Numbers with more than 15-16 significant digits truncate to the same
        // double, matching the behavior of JSONAssert and FluentAssertions.
        "{\"key\": 12345678901234567890123456789}"
            .Should()
            .BeEquivalentTo("{\"key\": 12345678901234567890123456788}");
    }

    [Fact]
    public void LargeNumberMismatch_ShouldReportPathAndValue()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "{\"key\": 1e3}".Should().BeEquivalentTo("{\"key\": 1001}")
        );

        Assert.Contains("$.key", exception.Message);
    }

    [Fact]
    public void Number_ShouldNotBeEquivalentToString()
    {
        Assert.Throws<JsonAssertionException>(() =>
            "{\"key\": 2}".Should().BeEquivalentTo("{\"key\": \"2\"}")
        );
    }

    [Fact]
    public void Bool_ShouldNotBeEquivalentToNumber()
    {
        Assert.Throws<JsonAssertionException>(() =>
            "{\"key\": 1}".Should().BeEquivalentTo("{\"key\": true}")
        );
    }
}
