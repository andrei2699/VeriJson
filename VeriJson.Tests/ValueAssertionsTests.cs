namespace VeriJson.Tests;

public class ValueAssertionsTests
{
    public class BooleanValues
    {
        [Fact]
        public void BeTrue_WithTrue_ShouldPass()
        {
            "true".Should().BeTrue();
        }

        [Fact]
        public void BeTrue_WithFalse_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() => "false".Should().BeTrue());

            Assert.Equal("Expected true but got false (False)", exception.Message);
        }

        [Fact]
        public void BeFalse_WithFalse_ShouldPass()
        {
            "false".Should().BeFalse();
        }

        [Fact]
        public void BeFalse_WithTrue_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() => "true".Should().BeFalse());

            Assert.Equal("Expected false but got true (True)", exception.Message);
        }

        [Fact]
        public void NotBeTrue_WithFalse_ShouldPass()
        {
            "false".Should().Not.BeTrue();
        }

        [Fact]
        public void NotBeTrue_WithTrue_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "true".Should().Not.BeTrue()
            );

            Assert.Equal("Did not expect true, but got it", exception.Message);
        }

        [Fact]
        public void NotBeFalse_WithTrue_ShouldPass()
        {
            "true".Should().Not.BeFalse();
        }
    }

    public class EmptyValues
    {
        [Theory]
        [InlineData("\"\"")]
        [InlineData("[]")]
        [InlineData("{}")]
        public void BeEmpty_WithEmptyValue_ShouldPass(string json)
        {
            json.Should().BeEmpty();
        }

        [Fact]
        public void BeEmpty_WithNonEmptyString_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "\"abc\"".Should().BeEmpty()
            );

            Assert.Equal("Expected an empty string but got one of length 3", exception.Message);
        }

        [Fact]
        public void BeEmpty_WithNonEmptyArray_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "[1, 2, 3]".Should().BeEmpty()
            );

            Assert.Equal("Expected an empty array but got one with 3 elements", exception.Message);
        }

        [Fact]
        public void BeEmpty_WithNonEmptyObject_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "{\"key\": 1}".Should().BeEmpty()
            );

            Assert.Equal("Expected an empty object but got one with properties", exception.Message);
        }

        [Fact]
        public void BeEmpty_WithNumber_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() => "1".Should().BeEmpty());
        }

        [Theory]
        [InlineData("\"\"")]
        [InlineData("[]")]
        [InlineData("{}")]
        [InlineData("null")]
        public void BeNullOrEmpty_WithNullOrEmptyValue_ShouldPass(string json)
        {
            json.Should().BeNullOrEmpty();
        }

        [Fact]
        public void BeNullOrEmpty_WithValue_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() => "{\"key\": 1}".Should().BeNullOrEmpty());
        }

        [Fact]
        public void NotBeEmpty_WithNonEmptyValue_ShouldPass()
        {
            "\"x\"".Should().Not.BeEmpty();
            "[1]".Should().Not.BeEmpty();
            "{\"key\": 1}".Should().Not.BeEmpty();
        }

        [Fact]
        public void NotBeEmpty_WithEmptyValue_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() => "[]".Should().Not.BeEmpty());
        }

        [Fact]
        public void NotBeNullOrEmpty_WithValue_ShouldPass()
        {
            "\"x\"".Should().Not.BeNullOrEmpty();
        }

        [Fact]
        public void NotBeNullOrEmpty_WithEmpty_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() => "null".Should().Not.BeNullOrEmpty());
        }
    }

    public class NumberComparisons
    {
        [Fact]
        public void BeGreaterThan_WithGreaterValue_ShouldPass()
        {
            "5".Should().BeGreaterThan(4);
            "5".Should().BeGreaterThanOrEqualTo(5);
        }

        [Fact]
        public void BeGreaterThan_WithSmallerValue_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "3".Should().BeGreaterThan(5)
            );

            Assert.Equal("Expected a number greater than 5 but got 3", exception.Message);
        }

        [Fact]
        public void BeGreaterThanOrEqualTo_WithSmallerValue_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "3".Should().BeGreaterThanOrEqualTo(5)
            );

            Assert.Equal(
                "Expected a number greater than or equal to 5 but got 3",
                exception.Message
            );
        }

        [Fact]
        public void BeLessThan_WithSmallerValue_ShouldPass()
        {
            "3".Should().BeLessThan(5);
            "5".Should().BeLessThanOrEqualTo(5);
        }

        [Fact]
        public void BeLessThan_WithGreaterValue_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() => "7".Should().BeLessThan(5));

            Assert.Equal("Expected a number less than 5 but got 7", exception.Message);
        }

        [Fact]
        public void BeLessThanOrEqualTo_WithGreaterValue_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "7".Should().BeLessThanOrEqualTo(5)
            );

            Assert.Equal("Expected a number less than or equal to 5 but got 7", exception.Message);
        }

        [Fact]
        public void NumberComparison_WithNonNumber_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "\"5\"".Should().BeGreaterThan(1)
            );

            Assert.Equal("Expected a number but got \"5\" (String)", exception.Message);
        }

        [Fact]
        public void NumberComparison_WithFloatingPointValues_ShouldPass()
        {
            "2.5".Should().BeGreaterThan(2.4);
            "2.4".Should().BeLessThan(2.5);
        }

        [Fact]
        public void NotBeGreaterThan_WithSmallerValue_ShouldPass()
        {
            "3".Should().Not.BeGreaterThan(5);
        }

        [Fact]
        public void NotBeGreaterThan_WithGreaterValue_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "7".Should().Not.BeGreaterThan(5)
            );

            Assert.Equal("Did not expect a number greater than 5, but got 7", exception.Message);
        }

        [Fact]
        public void NotBeLessThan_WithGreaterValue_ShouldPass()
        {
            "7".Should().Not.BeLessThan(5);
        }

        [Fact]
        public void NotNumberComparison_WithNonNumber_ShouldPass()
        {
            "\"x\"".Should().Not.BeGreaterThan(5);
            "\"x\"".Should().Not.BeLessThan(5);
        }
    }
}
