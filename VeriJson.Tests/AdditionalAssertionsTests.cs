namespace VeriJson.Tests;

public class AdditionalAssertionsTests
{
    public class KindAssertions
    {
        [Fact]
        public void BeObject_WithObject_ShouldPass()
        {
            "{}".Should().BeObject();
        }

        [Fact]
        public void BeObject_WithArray_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() => "[]".Should().BeObject());

            Assert.Equal("Expected an object but got [] (Array)", exception.Message);
        }

        [Fact]
        public void BeArray_WithArray_ShouldPass()
        {
            "[1, 2]".Should().BeArray();
        }

        [Fact]
        public void BeArray_WithNumber_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() => "2".Should().BeArray());

            Assert.Equal("Expected an array but got 2 (Number)", exception.Message);
        }

        [Fact]
        public void BeString_WithString_ShouldPass()
        {
            "\"text\"".Should().BeString();
        }

        [Fact]
        public void BeNumber_WithNumber_ShouldPass()
        {
            "2.5".Should().BeNumber();
        }

        [Fact]
        public void BeNumber_WithString_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "\"2\"".Should().BeNumber()
            );

            Assert.Equal("Expected a number but got \"2\" (String)", exception.Message);
        }

        [Fact]
        public void BeBoolean_WithTrueAndFalse_ShouldPass()
        {
            "true".Should().BeBoolean();
            "false".Should().BeBoolean();
        }

        [Fact]
        public void BeBoolean_WithNumber_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() => "1".Should().BeBoolean());
        }

        [Fact]
        public void BeNull_WithNull_ShouldPass()
        {
            "null".Should().BeNull();
        }

        [Fact]
        public void BeNull_WithNumber_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() => "2".Should().BeNull());

            Assert.Equal("Expected null but got 2 (Number)", exception.Message);
        }

        [Fact]
        public void NotBeNull_WithValue_ShouldPass()
        {
            "2".Should().NotBeNull();
            "\"x\"".Should().NotBeNull();
            "{}".Should().NotBeNull();
        }

        [Fact]
        public void NotBeNull_WithNull_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "null".Should().NotBeNull()
            );

            Assert.Equal("Expected a value but got null", exception.Message);
        }
    }

    public class CountAssertions
    {
        [Fact]
        public void HaveCount_WithMatchingCount_ShouldPass()
        {
            "[1, 2, 3]".Should().HaveCount(3);
        }

        [Fact]
        public void HaveCount_WithDifferentCount_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "[1, 2]".Should().HaveCount(3)
            );

            Assert.Equal("Expected array of length 3 but got 2", exception.Message);
        }

        [Fact]
        public void HaveCount_WithEmptyArray_ShouldPass()
        {
            "[]".Should().HaveCount(0);
        }

        [Fact]
        public void HaveCount_WithObject_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() => "{}".Should().HaveCount(0));
        }
    }

    public class PropertyAssertions
    {
        [Fact]
        public void HaveProperty_WithExistingKey_ShouldPass()
        {
            "{\"key\": \"value\"}".Should().HaveProperty("key");
        }

        [Fact]
        public void HaveProperty_WithMissingKey_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "{\"other\": 1}".Should().HaveProperty("key")
            );

            Assert.Equal("key 'key' was not found", exception.Message);
        }

        [Fact]
        public void HaveProperty_WithNestedKey_ShouldThrowException()
        {
            // HaveProperty checks the root object only
            Assert.Throws<JsonAssertionException>(() =>
                "{\"data\": {\"key\": 1}}".Should().HaveProperty("key")
            );
        }

        [Fact]
        public void HaveProperty_WithArray_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() => "[]".Should().HaveProperty("key"));
        }
    }

    public class ValueAtPathAssertions
    {
        [Fact]
        public void HaveValueAtPath_WithMatchingValue_ShouldPass()
        {
            "{\"data\": {\"name\": \"x\", \"count\": 2}}"
                .Should()
                .HaveValueAtPath("$.data.name", "\"x\"");
            "{\"data\": {\"name\": \"x\", \"count\": 2}}"
                .Should()
                .HaveValueAtPath("data.count", "2.0");
        }

        [Fact]
        public void HaveValueAtPath_WithArrayIndex_ShouldPass()
        {
            "{\"items\": [1, 2, 3]}".Should().HaveValueAtPath("$.items[2]", "3");
        }

        [Fact]
        public void HaveValueAtPath_WithObjectValue_ShouldPass()
        {
            "{\"data\": {\"name\": \"x\"}}".Should().HaveValueAtPath("data", "{\"name\": \"x\"}");
        }

        [Fact]
        public void HaveValueAtPath_WithMismatchingValue_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "{\"data\": {\"name\": \"x\"}}".Should().HaveValueAtPath("$.data.name", "\"y\"")
            );

            Assert.Equal(
                "Expected \"y\" (String) but got \"x\" (String) at $.data.name",
                exception.Message
            );
        }

        [Fact]
        public void HaveValueAtPath_WithMissingPath_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "{\"data\": {}}".Should().HaveValueAtPath("$.data.name", "\"x\"")
            );

            Assert.Equal("No value found at path '$.data.name'", exception.Message);
        }

        [Fact]
        public void HaveValueAtPath_WithIndexOutOfRange_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() =>
                "{\"items\": [1]}".Should().HaveValueAtPath("$.items[3]", "1")
            );
        }

        [Fact]
        public void HaveValueAtPath_WithWrongKindAtPath_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() =>
                "{\"items\": [1, 2]}".Should().HaveValueAtPath("$.items.name", "1")
            );
        }
    }
}
