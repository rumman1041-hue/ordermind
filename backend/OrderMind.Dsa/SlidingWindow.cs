namespace OrderMind.Dsa;

/// <summary>Rumman writes this. Used by ReportService.GetDailySalesAsync for the 7-day average line on the dashboard.</summary>
public static class SlidingWindow
{
    /// <summary>
    /// Returns an array the same length as <paramref name="values"/>. Item i is the average of the
    /// last <paramref name="windowSize"/> values ending at i. While fewer than windowSize values exist
    /// (the first few items), average whatever is available (item 0 = values[0]).
    /// Throws ArgumentException if windowSize is less than 1 or values is null.
    ///
    /// Idea (in words): keep a running sum. Moving to the next item, add the new value and subtract the value
    /// that just fell out of the window, so every item costs O(1) and the whole array O(n),
    /// instead of re-adding 7 numbers each time.
    /// </summary>
    public static decimal[] MovingAverage(decimal[] values, int windowSize)
    {
        throw new NotImplementedException("TODO (Rumman): write the sliding window yourself.");
    }
}
