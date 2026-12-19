public static class Counter
{
    public static int Next(int n) => unchecked(n + 1);

    [Prove]
    public static bool NextIncreases(int n) => Next(n) > n;

    public static long NextLong(int n) => (long)n + 1;

    [Prove]
    public static bool NextLongIncreases(int n) => NextLong(n) > n;
}
