using System.Text.Json;

namespace VeriJson;

public sealed class ShouldContinuation
{
    private readonly string _actual;

    internal ShouldContinuation(string actual)
    {
        _actual = actual;
    }

    public void BeEquivalentTo(string expected)
    {
        BeEquivalentTo(expected, _ => { });
    }

    public void BeEquivalentTo(string expected, Action<JsonEquivalenceOptions> configure)
    {
        var options = new JsonEquivalenceOptions();
        configure(options);
        JsonAssertor.Assert(_actual, expected, options);
    }
}
