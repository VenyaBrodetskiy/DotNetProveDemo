using System.Diagnostics.Contracts;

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

    static int CountAbove(int[] a, int limit, int[] totals)
    {
        int count = 0;

        for (int i = 0; i < a.Length; i++)
        {
            Prove.Invariant(0 <= i && i <= a.Length);
            Prove.Invariant(0 <= count && count <= i);
            Prove.Invariant(
                count == (i == 0 ? 0 : totals[i - 1]));
            Prove.Decreases((long)a.Length - i);

            if (a[i] > limit)
                count++;
        }

        return count;
    }

    [Prove]
    static bool CountsExactly(int[] a, int limit, int[] totals)
    {
        Prove.Assume(a != totals && totals.Length == a.Length);
        Prove.Assume(Contract.ForAll(0, a.Length, k =>
            totals[k] == (k == 0 ? 0 : totals[k - 1])
                       + (a[k] > limit ? 1 : 0)));

        int result = CountAbove(a, limit, totals);
        return result == (a.Length == 0 ? 0 : totals[a.Length - 1]);
    }
}
