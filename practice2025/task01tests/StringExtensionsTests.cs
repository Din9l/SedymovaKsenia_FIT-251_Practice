using task01;
using Xunit;

namespace task01tests;

public class StringExtensionsTests
{
    [Fact]
    public void ValidPalindrome_ReturnsTrue()
    {
        Assert.True("А роза упала на лапу Азора".IsPalindrome());
    }

    [Fact]
    public void NotPalindrome_ReturnsFalse()
    {
        Assert.False("Hello, world!".IsPalindrome());
    }

    [Fact]
    public void EmptyString_ReturnsFalse()
    {
        Assert.False("".IsPalindrome());
    }

    [Fact]
    public void WithPunctuation_ReturnsTrue()
    {
        Assert.True("Was it a car or a cat I saw?".IsPalindrome());
    }
}
