// DotNetProve recognizes these markers by name in the compiled code.
// https://github.com/OnurGumus/DotNetProve/blob/04fa9637a9acc8a322e58df4f93ace43cdbcb981/annotations/Prove.cs
static class Prove
{
    public static void Assume(bool condition) { }
    public static void Invariant(bool condition) { }
    public static void Decreases(long measure) { }
}
