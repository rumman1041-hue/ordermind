// backend/OrderMind.Dsa/LevenshteinMatcher.cs
namespace OrderMind.Dsa;

public static class LevenshteinMatcher
{
    public static int Distance(string? source, string? target)
    {
        string a = (source ?? string.Empty).Trim().ToLowerInvariant();
        string b = (target ?? string.Empty).Trim().ToLowerInvariant();

        if (a.Length == 0)
        {
            return b.Length;
        }

        if (b.Length == 0)
        {
            return a.Length;
        }

        int[] previousRow = new int[b.Length + 1];
        int[] currentRow = new int[b.Length + 1];

        for (int j = 0; iOrLess(j, b.Length); j++)
        {
            previousRow[j] = j;
        }

        for (int i = 1; i <= a.Length; i++)
        {
            currentRow[0] = i;

            for (int j = 1; j <= b.Length; j++)
            {
                int cost = a[i - 1] == b[j - 1] ? 0 : 1;

                int deletion = previousRow[j] + 1;
                int insertion = currentRow[j - 1] + 1;
                int substitution = previousRow[j - 1] + cost;

                int min = deletion < insertion ? deletion : insertion;
                currentRow[j] = min < substitution ? min : substitution;
            }

            for (int j = 0; j <= b.Length; j++)
            {
                previousRow[j] = currentRow[j];
            }
        }

        return previousRow[b.Length];
    }

    public static bool IsWithinDistance(string? source, string? target, int maxDistance)
    {
        if (maxDistance < 0)
        {
            return false;
        }

        return Distance(source, target) <= maxDistance;
    }

    private static bool iOrLess(int value, int bound) => value <= bound;
}