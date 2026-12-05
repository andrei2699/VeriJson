namespace VeriJson;

public sealed class JsonEquivalenceOptions
{
    internal NumericComparisonMode NumericComparison { get; private set; } =
        NumericComparisonMode.Value;

    internal double NumericTolerance { get; private set; }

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
}
