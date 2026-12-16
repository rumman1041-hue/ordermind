using OrderMind.Dsa;

namespace OrderMind.Tests.Dsa;

// HOW TO USE: write SlidingWindow.MovingAverage, then delete the Skip = "..." part of each test, one at a time.
public class SlidingWindowTests
{
    private const string Todo = "Remove Skip after you implement SlidingWindow";

    [Fact(Skip = Todo)]
    public void FullWindow_AveragesTheLastSevenValues()
    {
        var values = new decimal[] { 10, 20, 30, 40, 50, 60, 70, 80 };

        var result = SlidingWindow.MovingAverage(values, 7);

        Assert.Equal(40m, result[6]);  // (10+..+70)/7
        Assert.Equal(50m, result[7]);  // (20+..+80)/7
    }

    [Fact(Skip = Todo)]
    public void FirstItems_AverageWhateverIsAvailable()
    {
        var result = SlidingWindow.MovingAverage(new decimal[] { 10, 20, 30 }, 7);

        Assert.Equal(new decimal[] { 10, 15, 20 }, result);
    }

    [Fact(Skip = Todo)]
    public void EmptyInput_ReturnsEmptyArray()
    {
        Assert.Empty(SlidingWindow.MovingAverage(Array.Empty<decimal>(), 7));
    }

    [Fact(Skip = Todo)]
    public void WindowOfOne_ReturnsTheSameValues()
    {
        var values = new decimal[] { 5, 0, 9 };

        Assert.Equal(values, SlidingWindow.MovingAverage(values, 1));
    }

    [Fact(Skip = Todo)]
    public void WindowBiggerThanInput_IsARunningAverage()
    {
        var result = SlidingWindow.MovingAverage(new decimal[] { 4, 8 }, 30);

        Assert.Equal(new decimal[] { 4, 6 }, result);
    }

    [Fact(Skip = Todo)]
    public void AllZeros_StayZero()
    {
        Assert.All(SlidingWindow.MovingAverage(new decimal[10], 7), v => Assert.Equal(0m, v));
    }

    [Fact(Skip = Todo)]
    public void InvalidWindowOrNullInput_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => SlidingWindow.MovingAverage(new decimal[] { 1 }, 0));
        Assert.Throws<ArgumentException>(() => SlidingWindow.MovingAverage(null!, 7));
    }

    [Fact(Skip = Todo)]
    public void DoesNotChangeTheInputArray()
    {
        var values = new decimal[] { 1, 2, 3, 4 };

        SlidingWindow.MovingAverage(values, 2);

        Assert.Equal(new decimal[] { 1, 2, 3, 4 }, values);
    }
}
