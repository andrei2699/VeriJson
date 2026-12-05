using System.Text.Json;
using System.Text.Json.Nodes;

namespace VeriJson.Tests;

public class InputOverloadsTests
{
    private const string Expected = """
        {
            "name": "Widget",
            "id": 123,
            "active": true
        }
        """;

    [Fact]
    public void JsonElementInput_ShouldBeEquivalentToExpectedJson()
    {
        var element = JsonDocument
            .Parse(
                """
                {
                    "id": 123,
                    "name": "Widget",
                    "active": true,
                    "extra": "ignored"
                }
                """
            )
            .RootElement;

        element.Should().BeEquivalentTo(Expected);
    }

    [Fact]
    public void JsonElementInput_WithMismatch_ShouldThrowException()
    {
        var element = JsonDocument.Parse("""{"name": "Gadget", "id": 123}""").RootElement;

        var exception = Assert.Throws<JsonAssertionException>(() =>
            element.Should().BeEquivalentTo(Expected)
        );

        Assert.Contains(
            "Expected \"Widget\" (String) but got \"Gadget\" (String) at $.name",
            exception.Message
        );
    }

    [Fact]
    public void JsonDocumentInput_ShouldBeEquivalentToExpectedJson()
    {
        using var document = JsonDocument.Parse(
            """{"name": "Widget", "id": 123, "active": true}"""
        );

        document.Should().BeEquivalentTo(Expected);
    }

    [Fact]
    public void JsonNodeInput_ShouldBeEquivalentToExpectedJson()
    {
        JsonNode node = JsonNode.Parse("""{"name": "Widget", "id": 123, "active": true}""")!;

        node.Should().BeEquivalentTo(Expected);
    }

    [Fact]
    public void JsonNodeInput_WithMismatch_ShouldThrowException()
    {
        JsonNode node = JsonNode.Parse("""{"name": "Gadget", "id": 123}""")!;

        Assert.Throws<JsonAssertionException>(() => node.Should().BeEquivalentTo(Expected));
    }

    [Fact]
    public void ObjectInput_WithDefaultSerialization_ShouldBeEquivalentToExpectedJson()
    {
        var widget = new Widget("Widget", 123, true);

        widget
            .Should()
            .BeEquivalentTo(
                """
                {
                    "Name": "Widget",
                    "Id": 123,
                    "Active": true
                }
                """
            );
    }

    [Fact]
    public void ObjectInput_WithCamelCaseOptions_ShouldBeEquivalentToExpectedJson()
    {
        var widget = new Widget("Widget", 123, true);
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        widget.Should(options).BeEquivalentTo(Expected);
    }

    [Fact]
    public void ObjectInput_WithCamelCaseOptions_AndMismatch_ShouldThrowException()
    {
        var widget = new Widget("Gadget", 123, true);
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        Assert.Throws<JsonAssertionException>(() =>
            widget.Should(options).BeEquivalentTo(Expected)
        );
    }

    [Fact]
    public void ObjectInput_WithExtraProperties_ShouldBeEquivalentToExpectedJson()
    {
        var widget = new ExtendedWidget("Widget", 123, true, "extra");

        widget
            .Should()
            .BeEquivalentTo(
                """
                {
                    "Name": "Widget",
                    "Id": 123,
                    "Active": true
                }
                """
            );
    }

    [Fact]
    public void ObjectInput_WithMismatch_ShouldThrowException()
    {
        var widget = new Widget("Gadget", 123, true);

        Assert.Throws<JsonAssertionException>(() =>
            widget
                .Should()
                .BeEquivalentTo(
                    """
                    {
                        "Name": "Widget",
                        "Id": 123,
                        "Active": true
                    }
                    """
                )
        );
    }

    [Fact]
    public void AnonymousObjectInput_ShouldBeEquivalentToExpectedJson()
    {
        var widget = new
        {
            Name = "Widget",
            Id = 123,
            Active = true,
        };

        widget
            .Should()
            .BeEquivalentTo(
                """
                {
                    "Name": "Widget",
                    "Id": 123,
                    "Active": true
                }
                """
            );
    }

    [Fact]
    public void DictionaryInput_ShouldBeEquivalentToExpectedJson()
    {
        var widget = new Dictionary<string, object>
        {
            ["name"] = "Widget",
            ["id"] = 123,
            ["active"] = true,
        };

        widget.Should().BeEquivalentTo(Expected);
    }

    [Fact]
    public void ListInput_ShouldBeEquivalentToExpectedJson()
    {
        var items = new List<int> { 1, 2, 3 };

        items.Should().BeEquivalentTo("[1, 2, 3]");
    }

    private sealed record Widget(string Name, int Id, bool Active);

    private sealed record ExtendedWidget(string Name, int Id, bool Active, string Extra);
}
