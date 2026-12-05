namespace VeriJson.Tests;

public class AssertionMessagesTests
{
    [Fact]
    public void NestedMissingKey_ShouldReportFullKeyPath()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "{\"data\": {}}".Should().BeEquivalentTo("{\"data\": {\"name\": \"x\"}}")
        );

        Assert.Equal("key 'name' was not found at $.data.name", exception.Message);
    }

    [Fact]
    public void StringValues_ShouldBeQuotedInMessages()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "{\"key\": \"x\"}".Should().BeEquivalentTo("{\"key\": \"y\"}")
        );

        Assert.Equal("Expected \"y\" (String) but got \"x\" (String) at $.key", exception.Message);
    }

    [Fact]
    public void HaveValueAtPath_Mismatch_ShouldReportPath()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "{\"data\": {\"items\": [1, 2, 3]}}".Should().HaveValueAtPath("$.data.items[2]", "4")
        );

        Assert.Equal(
            "Expected 4 (Number) but got 3 (Number) at $.data.items[2]",
            exception.Message
        );
    }

    [Fact]
    public void HaveValueAtPath_ObjectMismatch_ShouldReportNestedPath()
    {
        var exception = Assert.Throws<JsonAssertionException>(() =>
            "{\"data\": {\"name\": \"x\"}}".Should().HaveValueAtPath("$.data", "{\"name\": \"y\"}")
        );

        Assert.Equal(
            "Expected \"y\" (String) but got \"x\" (String) at $.data.name",
            exception.Message
        );
    }
}
