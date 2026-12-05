namespace VeriJson.Tests;

public class NumericComparisonOptionsTests
{
    public class ValueMode
    {
        [Theory]
        [InlineData("{\"key\": 2}", "{\"key\": 2.0}")]
        [InlineData("{\"key\": 1e3}", "{\"key\": 1000}")]
        [InlineData("{\"key\": -0.0}", "{\"key\": 0.0}")]
        public void DifferentNotationsOfSameValue_ShouldBeEquivalent(string actual, string expected)
        {
            actual.Should().BeEquivalentTo(expected);
        }

        [Theory]
        [InlineData("{\"key\": 0.3}", "{\"key\": 0.30000000000000004}")]
        [InlineData("{\"key\": 2}", "{\"key\": 2.5}")]
        public void DifferentValues_ShouldThrowException(string actual, string expected)
        {
            Assert.Throws<JsonAssertionException>(() => actual.Should().BeEquivalentTo(expected));
        }
    }

    public class StrictNotationMode
    {
        [Fact]
        public void SameNotation_ShouldBeEquivalent()
        {
            "{\"key\": 2.0}"
                .Should()
                .BeEquivalentTo("{\"key\": 2.0}", options => options.WithStrictNumericNotation());
        }

        [Theory]
        [InlineData("{\"key\": 2}", "{\"key\": 2.0}")]
        [InlineData("{\"key\": 2.0}", "{\"key\": 2.00}")]
        [InlineData("{\"key\": 1e3}", "{\"key\": 1000}")]
        [InlineData("{\"key\": 0.3}", "{\"key\": 0.30000000000000004}")]
        public void DifferentNotations_ShouldThrowException(string actual, string expected)
        {
            Assert.Throws<JsonAssertionException>(() =>
                actual
                    .Should()
                    .BeEquivalentTo(expected, options => options.WithStrictNumericNotation())
            );
        }

        [Fact]
        public void DifferentNotations_ShouldReportExpectedNotation()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "{\"key\": 2}"
                    .Should()
                    .BeEquivalentTo("{\"key\": 2.0}", options =>
                        options.WithStrictNumericNotation()
                    )
            );

            Assert.Equal("Expected 2.0 (Number) but got 2 (Number) at $.key", exception.Message);
        }
    }

    public class ToleranceMode
    {
        [Fact]
        public void ValuesWithinTolerance_ShouldBeEquivalent()
        {
            "{\"key\": 0.3}"
                .Should()
                .BeEquivalentTo("{\"key\": 0.30000000000000004}", options =>
                    options.WithNumericTolerance(0.001)
                );
        }

        [Fact]
        public void ValuesOutsideTolerance_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() =>
                "{\"key\": 1.0}"
                    .Should()
                    .BeEquivalentTo("{\"key\": 2.0}", options => options.WithNumericTolerance(0.5))
            );
        }

        [Fact]
        public void ValuesExactlyAtTolerance_ShouldBeEquivalent()
        {
            "{\"key\": 1.0}"
                .Should()
                .BeEquivalentTo("{\"key\": 1.5}", options => options.WithNumericTolerance(0.5));
        }

        [Fact]
        public void NegativeTolerance_ShouldThrowArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                "{\"key\": 1}"
                    .Should()
                    .BeEquivalentTo("{\"key\": 1}", options => options.WithNumericTolerance(-0.1))
            );
        }
    }
}
