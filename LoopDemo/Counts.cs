using System.Linq;

public static class Counts
{
    static int CountAbove(int[] a, int limit)
    {
        int count = 0;

        foreach (var x in a)
        {
            if (x > limit)
                count++;
        }

        return count;
    }

    [Prove]
    static bool CountsExactly(int[] a, int limit)
        => CountAbove(a, limit) == a.Count(x => x > limit);
}
