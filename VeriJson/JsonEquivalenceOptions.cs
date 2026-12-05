namespace VeriJson;

public sealed class JsonEquivalenceOptions
{
    internal NumericComparisonMode NumericComparison { get; private set; } =
        NumericComparisonMode.Value;

    internal double NumericTolerance { get; private set; }

    internal bool KeyCaseInsensitive { get; private set; }

    internal bool ArrayOrderIgnored { get; private set; }

    internal bool ExtraPropertiesForbidden { get; private set; }

    public JsonEquivalenceOptions WithStrictNumericNotation()
    {
        NumericComparison = NumericComparisonMode.StrictNotation;
        return this;
    }

    public JsonEquivalenceOptions WithNumericTolerance(double tolerance)
    {
        if (double.IsNaN(tolerance) || tolerance < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(tolerance),
                tolerance,
                "Tolerance must be a non-negative number."
            );
        }

        NumericComparison = NumericComparisonMode.Tolerance;
        NumericTolerance = tolerance;
        return this;
    }

    /// <summary>
    ///     Object properties are matched case-insensitively, so {"name": "x"}
    ///     is equivalent to {"Name": "x"}.
    /// </summary>
    public JsonEquivalenceOptions IgnoringKeyCase()
    {
        KeyCaseInsensitive = true;
        return this;
    }

    /// <summary>
    ///     Array elements may appear in any order, so [1, 2] is equivalent to [2, 1].
    /// </summary>
    public JsonEquivalenceOptions IgnoringArrayOrder()
    {
        ArrayOrderIgnored = true;
        return this;
    }

    /// <summary>
    ///     Properties present in the actual JSON but absent from the expected JSON
    ///     cause a failure. By default, extra properties are ignored.
    /// </summary>
    public JsonEquivalenceOptions DisallowingExtraProperties()
    {
        ExtraPropertiesForbidden = true;
        return this;
    }
}
