namespace VeriJson;

public enum NumericComparisonMode
{
    /// <summary>
    ///     Numbers are compared as double, so different notations of the same value
    ///     are equivalent (2 == 2.0, 1e3 == 1000). This matches the behavior of other
    ///     JSON assertion libraries such as JSONAssert and FluentAssertions.
    /// </summary>
    Value = 0,

    /// <summary>
    ///     Numbers are compared by their literal representation, so 2, 2.0 and 2.00
    ///     are all different values. Useful to catch serializer type drift (a double
    ///     property serialized as 2.0 where an int-shaped 2 was expected).
    /// </summary>
    StrictNotation = 1,

    /// <summary>
    ///     Numbers are compared as double with a tolerance, so values within the
    ///     configured distance are equivalent, including floating-point noise.
    /// </summary>
    Tolerance = 2,
}
