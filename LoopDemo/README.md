# Counting values above a limit

For `[8, 5, 9]` and a limit of `5`, the answer is `2`. The middle value equals the limit, so it doesn't count.

[CountAbove](Counts.cs) uses a `foreach` loop. The proof compares its result directly with LINQ's definition of the count.

```csharp
[Prove]
static bool CountsExactly(int[] a, int limit)
    => CountAbove(a, limit) == a.Count(x => x > limit);
```

Run these commands from the repository root with the .NET 10 SDK. Use Release so DotNetProve can recognize the optimized loop.

```sh
dotnet tool restore
dotnet build LoopDemo -c Release
dotnet prove LoopDemo/bin/Release/net10.0/LoopDemo.dll
```

Expect `CountsExactly` to pass for every non-null `int[]`, including an empty array, and every `int` limit.

Now change only the condition in the loop. Leave the LINQ expression alone.

```diff
- if (x > limit)
+ if (x >= limit)
```

Build and run the check again. Expect `FAIL CountsExactly` and exit code 1. Even a single value exposes the bug. With `[5]` and a limit of `5`, the loop returns `1` and LINQ returns `0`.
