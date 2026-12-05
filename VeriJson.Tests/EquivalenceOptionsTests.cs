namespace VeriJson.Tests;

public class EquivalenceOptionsTests
{
    public class ExtraProperties
    {
        [Fact]
        public void ExtraProperties_AreIgnoredByDefault()
        {
            "{\"name\": \"x\", \"extra\": 1}".Should().BeEquivalentTo("{\"name\": \"x\"}");
        }

        [Fact]
        public void ExtraProperties_WhenDisallowed_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "{\"name\": \"x\", \"extra\": 1}"
                    .Should()
                    .BeEquivalentTo("{\"name\": \"x\"}", options =>
                        options.DisallowingExtraProperties()
                    )
            );

            Assert.Equal("extra key 'extra' was not expected at $.extra", exception.Message);
        }

        [Fact]
        public void ExtraProperties_WhenDisallowed_Nested_ShouldReportPath()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "{\"data\": {\"name\": \"x\", \"extra\": 1}}"
                    .Should()
                    .BeEquivalentTo("{\"data\": {\"name\": \"x\"}}", options =>
                        options.DisallowingExtraProperties()
                    )
            );

            Assert.Equal("extra key 'extra' was not expected at $.data.extra", exception.Message);
        }

        [Fact]
        public void ExtraProperties_WhenDisallowed_WithExactProperties_ShouldBeEquivalent()
        {
            "{\"name\": \"x\"}"
                .Should()
                .BeEquivalentTo("{\"name\": \"x\"}", options =>
                    options.DisallowingExtraProperties()
                );
        }
    }

    public class KeyCase
    {
        [Fact]
        public void KeyCase_WhenIgnored_ShouldBeEquivalent()
        {
            "{\"Name\": \"x\", \"Id\": 1}"
                .Should()
                .BeEquivalentTo("{\"name\": \"x\", \"id\": 1}", options =>
                    options.IgnoringKeyCase()
                );
        }

        [Fact]
        public void KeyCase_WhenIgnored_Nested_ShouldBeEquivalent()
        {
            "{\"Data\": {\"Name\": \"x\"}}"
                .Should()
                .BeEquivalentTo("{\"data\": {\"name\": \"x\"}}", options =>
                    options.IgnoringKeyCase()
                );
        }

        [Fact]
        public void KeyCase_WhenNotIgnored_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() =>
                "{\"Name\": \"x\"}".Should().BeEquivalentTo("{\"name\": \"x\"}")
            );
        }

        [Fact]
        public void KeyCase_WhenIgnored_ButValueDiffers_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "{\"Name\": \"x\"}"
                    .Should()
                    .BeEquivalentTo("{\"name\": \"y\"}", options => options.IgnoringKeyCase())
            );

            Assert.Contains("Expected \"y\" (String) but got \"x\" (String)", exception.Message);
        }
    }

    public class ArrayOrder
    {
        [Fact]
        public void ArrayOrder_WhenIgnored_ShouldBeEquivalent()
        {
            "[3, 1, 2]"
                .Should()
                .BeEquivalentTo("[1, 2, 3]", options => options.IgnoringArrayOrder());
        }

        [Fact]
        public void ArrayOrder_WhenIgnored_WithDuplicates_ShouldBeEquivalent()
        {
            "[2, 1, 2]"
                .Should()
                .BeEquivalentTo("[2, 2, 1]", options => options.IgnoringArrayOrder());
        }

        [Fact]
        public void ArrayOrder_WhenIgnored_WithObjects_ShouldBeEquivalent()
        {
            """
                [{"id": 1}, {"id": 2}]
                """.Should().BeEquivalentTo("[{\"id\": 2}, {\"id\": 1}]", options =>
                options.IgnoringArrayOrder()
            );
        }

        [Fact]
        public void ArrayOrder_WhenIgnored_Nested_ShouldBeEquivalent()
        {
            "{\"items\": [3, 1, 2]}"
                .Should()
                .BeEquivalentTo("{\"items\": [1, 2, 3]}", options => options.IgnoringArrayOrder());
        }

        [Fact]
        public void ArrayOrder_WhenIgnored_ButElementMissing_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "[1, 2]".Should().BeEquivalentTo("[1, 3]", options => options.IgnoringArrayOrder())
            );

            Assert.Contains(
                "Expected element 3 (Number) was not found in the array in any order",
                exception.Message
            );
        }

        [Fact]
        public void ArrayOrder_WhenIgnored_AndDifferentLengths_ShouldThrowException()
        {
            var exception = Assert.Throws<JsonAssertionException>(() =>
                "[1, 2]"
                    .Should()
                    .BeEquivalentTo("[1, 2, 3]", options => options.IgnoringArrayOrder())
            );

            Assert.Contains("Expected array of length 3 but got 2", exception.Message);
            Assert.Contains(
                "Expected element 3 (Number) was not found in the array in any order",
                exception.Message
            );
        }

        [Fact]
        public void ArrayOrder_WhenIgnored_WithDuplicatesOfDifferentMultiplicity_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() =>
                "[2, 1, 2]"
                    .Should()
                    .BeEquivalentTo("[2, 2, 2]", options => options.IgnoringArrayOrder())
            );
        }

        [Fact]
        public void ArrayOrder_WhenNotIgnored_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() => "[2, 1]".Should().BeEquivalentTo("[1, 2]"));
        }
    }

    public class CombinedOptions
    {
        [Fact]
        public void KeyCase_And_ArrayOrder_Combined_ShouldBeEquivalent()
        {
            "{\"Items\": [2, 1]}"
                .Should()
                .BeEquivalentTo("{\"items\": [1, 2]}", options =>
                    options.IgnoringKeyCase().IgnoringArrayOrder()
                );
        }

        [Fact]
        public void StrictNotation_And_ExtraProperties_Combined_ShouldThrowException()
        {
            Assert.Throws<JsonAssertionException>(() =>
                "{\"id\": 2, \"extra\": true}"
                    .Should()
                    .BeEquivalentTo("{\"id\": 2.0}", options =>
                        options.WithStrictNumericNotation().DisallowingExtraProperties()
                    )
            );
        }
    }
}
