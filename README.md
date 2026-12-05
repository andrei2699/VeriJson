# VeriJson: Fluent JSON Assertions for .NET

**VeriJson** is a .NET library designed to make asserting JSON objects in your tests simple, intuitive, and highly
readable. Using a fluent API, VeriJson leverages `System.Text.Json` to provide powerful and flexible assertions for your
.NET applications.

## Why VeriJson?

Testing JSON responses or documents can often lead to verbose and hard-to-maintain assertion code. VeriJson aims to
solve this by:

* **Fluent Interface:** Chainable methods that make your assertions read like natural language.
* **Clear Error Messaging:** Get detailed error messages when assertions fail, pointing you directly to the discrepancy.
* **Configurability:** Customize assertion behaviors like case sensitivity, handling of extra properties, and numeric
  precision.
* **Lightweight and Focused:** Does one thing and does it well – JSON assertions.

## Installation

VeriJson is available on NuGet. You can install it using the .NET CLI:

```bash
dotnet add package VeriJson
```

Or via the NuGet Package Manager:

```bash
Install-Package VeriJson
```

## Getting Started

Once installed, you can start using VeriJson by adding the namespace and calling the Should() extension method on your
JSON string or JsonElement.

### Basic Usage

```csharp
using Xunit;
using VeriJson;

public class MyTests
{
    [Fact]
    public void GetWidget_ReturnsExpectedJson()
    {
        string json = @"{""name"":""Widget"", ""id"":123, ""active"":true}";

        json.Should().BeEquivalentTo(@"{""name"":""Widget"", ""id"":123, ""active"":true}");
    }
}
```

The expected JSON describes the subset you care about: properties present in the actual JSON but absent from the
expected JSON are ignored, and property order never matters. Extra strictness is one option away (see
[Options](#options)).

### Failure messages

When an assertion fails, `JsonAssertionException` lists every discrepancy with its JSON path:

```csharp
"{\"key\": true, \"boolean-key\": false}".Should()
    .BeEquivalentTo("{\"key\": \"value\", \"boolean-key\": true}");
```

```
Expected "value" (String) but got true (True) at $.key
Expected true (True) but got false (False) at $.boolean-key
```

## Supported inputs

`Should()` is available on the JSON representation your test already has:

```csharp
// string
"{\"id\": 1}".Should().BeEquivalentTo(expected);

// JsonElement (JsonSerializer.Deserialize<JsonElement>, HttpResponseMessage payloads)
element.Should().BeEquivalentTo(expected);

// JsonDocument
document.Should().BeEquivalentTo(expected);

// JsonNode (JsonNode.Parse)
node.Should().BeEquivalentTo(expected);

// any .NET object, serialized with default System.Text.Json settings
widget.Should().BeEquivalentTo(expected);

// any .NET object with custom serializer settings (e.g. camelCase)
var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
};
widget.Should(options).BeEquivalentTo(expected);
```

When given an object, VeriJson serializes it with `System.Text.Json` and asserts
on the resulting JSON. Note that property naming follows the serializer options
you pass (by default, C# property names are kept as-is).

## Assertions

| Assertion | Description |
|---|---|
| `BeEquivalentTo(expected)` | Deep structural equality; the expected JSON is a subset of the actual |
| `BeObject()` / `BeArray()` / `BeString()` / `BeNumber()` / `BeBoolean()` | Assert the root value kind |
| `BeNull()` / `NotBeNull()` | Assert the root is / is not `null` |
| `BeTrue()` / `BeFalse()` | Assert the root is the JSON boolean `true` / `false` |
| `BeEmpty()` / `BeNullOrEmpty()` | Assert the root string, array or object is empty (or `null`) |
| `HaveCount(n)` | Assert the root array has exactly `n` elements |
| `HaveProperty(key)` | Assert the root object contains `key` |
| `HaveValueAtPath(path, expected)` | Assert the value at `$.data.items[2].name` matches `expected` |
| `BeGreaterThan(n)` / `BeGreaterThanOrEqualTo(n)` / `BeLessThan(n)` / `BeLessThanOrEqualTo(n)` | Assert the root number satisfies the comparison |

```csharp
"[1, 2, 3]".Should().HaveCount(3);
"{\"name\": \"Widget\"}".Should().HaveProperty("name");
"{\"data\": {\"items\": [1, 2, 3]}}".Should().HaveValueAtPath("$.data.items[2]", "3");
"true".Should().BeTrue();
"5".Should().BeGreaterThan(4);
"[]".Should().BeEmpty();
```

Every assertion is also available negated through `Not`:

```csharp
"[1, 2]".Should().Not.HaveCount(3);
"{\"key\": 1}".Should().Not.BeEquivalentTo("{\"key\": 2}");
"{\"data\": {\"name\": \"x\"}}".Should().Not.HaveValueAtPath("$.data.name", "\"y\"");
"1".Should().Not.BeString();
```

## Options

Assertions that support configuration take an options lambda:

```csharp
json.Should().BeEquivalentTo(expected, options => options
    .WithStrictNumericNotation());
```

### Numeric comparison

By default, numbers are compared by numeric value as `double`, so different notations of the same number are equivalent:

```csharp
"{\"key\": 2}".Should().BeEquivalentTo("{\"key\": 2.0}");    // equivalent
"{\"key\": 1e3}".Should().BeEquivalentTo("{\"key\": 1000}"); // equivalent
```

This matches other JSON assertion libraries such as JSONAssert and FluentAssertions. Note that two distinct values with more than 15-16 significant digits truncate to the same `double` and compare equal.

#### `WithStrictNumericNotation()`

Numbers must match their literal representation, so `2`, `2.0` and `2.00` are all different values. Useful to catch serializer type drift (e.g. a `double` property serialized as `2.0` where an int-shaped `2` was expected):

```csharp
"{\"key\": 2}".Should().BeEquivalentTo(
    "{\"key\": 2.0}",
    options => options.WithStrictNumericNotation()); // throws
```

#### `WithNumericTolerance(double)`

Numbers are compared as `double` with a tolerance, so values within the configured distance are equivalent — including floating-point noise:

```csharp
"{\"key\": 0.3}".Should().BeEquivalentTo(
    "{\"key\": 0.30000000000000004}",
    options => options.WithNumericTolerance(0.001)); // equivalent
```

### Extra properties

By default, properties present in the actual JSON but absent from the expected JSON are ignored, so the expected JSON describes the subset you care about.

#### `DisallowingExtraProperties()`

Fails when the actual JSON contains properties the expected JSON does not have — useful to catch unexpected API additions:

```csharp
"{\"name\": \"x\", \"extra\": 1}".Should().BeEquivalentTo(
    "{\"name\": \"x\"}",
    options => options.DisallowingExtraProperties()); // throws: extra key 'extra' was not expected
```

### Key case

Property names are matched case-sensitively by default.

#### `IgnoringKeyCase()`

Property names are matched case-insensitively, so `{"Name": "x"}` is equivalent to `{"name": "x"}` — useful when different layers of a system disagree on naming conventions:

```csharp
"{\"Name\": \"x\", \"Id\": 1}".Should().BeEquivalentTo(
    "{\"name\": \"x\", \"id\": 1}",
    options => options.IgnoringKeyCase()); // equivalent
```

### Array order

Array elements are compared positionally by default.

#### `IgnoringArrayOrder()`

Array elements may appear in any order, so `[3, 1, 2]` is equivalent to `[1, 2, 3]` — useful when the API does not guarantee ordering:

```csharp
"[3, 1, 2]".Should().BeEquivalentTo(
    "[1, 2, 3]",
    options => options.IgnoringArrayOrder()); // equivalent
```

Unordered comparison is multiset-based: duplicates must match one-to-one, so `[2, 1, 2]` is not equivalent to `[2, 2, 2]`.
