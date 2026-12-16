// backend/OrderMind.Tests/LevenshteinMatcherTests.cs
using OrderMind.Dsa;
using Xunit;

namespace OrderMind.Tests;

public sealed class LevenshteinMatcherTests
{
    [Fact]
    public void Distance_IdenticalCaseInsensitive_ReturnsZero()
    {
        int dist = LevenshteinMatcher.Distance("Dalda Ghee", "dalda ghee");
        Assert.Equal(0, dist);
    }

    [Fact]
    public void Distance_SingleTypo_ReturnsOne()
    {
        int dist = LevenshteinMatcher.Distance("Suger", "Sugar");
        Assert.Equal(1, dist);
    }

    [Fact]
    public void Distance_EmptyStrings_ReturnsOtherLength()
    {
        Assert.Equal(4, LevenshteinMatcher.Distance("", "Rice"));
        Assert.Equal(3, LevenshteinMatcher.Distance("Tea", null));
        Assert.Equal(0, LevenshteinMatcher.Distance(null, ""));
    }

    [Fact]
    public void IsWithinDistance_RespectsThreshold_ReturnsExpectedResult()
    {
        Assert.True(LevenshteinMatcher.IsWithinDistance("Surff Excel", "Surf Excel", 1));
        Assert.False(LevenshteinMatcher.IsWithinDistance("Surff Excel", "Surf Excel", 0));
        Assert.False(LevenshteinMatcher.IsWithinDistance("Tea", "Tea", -1));
    }
}