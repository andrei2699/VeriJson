using System.Text.Json;
using System.Text.Json.Nodes;

namespace VeriJson;

public static class VeriJsonExtensions
{
    public static ShouldContinuation Should(this string actual)
    {
        return new ShouldContinuation(actual);
    }

    public static ShouldContinuation Should(this JsonElement actual)
    {
        return new ShouldContinuation(actual.GetRawText());
    }

    public static ShouldContinuation Should(this JsonDocument actual)
    {
        return new ShouldContinuation(actual.RootElement.GetRawText());
    }

    public static ShouldContinuation Should(this JsonNode actual)
    {
        return new ShouldContinuation(actual.ToJsonString());
    }

    public static ShouldContinuation Should(this object actual)
    {
        return new ShouldContinuation(JsonSerializer.Serialize(actual));
    }

    public static ShouldContinuation Should(this object actual, JsonSerializerOptions options)
    {
        return new ShouldContinuation(JsonSerializer.Serialize(actual, options));
    }
}
