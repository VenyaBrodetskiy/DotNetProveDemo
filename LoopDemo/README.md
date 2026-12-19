# Counting values above a limit

For `[8, 5, 9]` and a limit of `5`, the answer is `2`. The running totals are `[1, 1, 2]`.

[Counts.cs](Counts.cs) starts with the original two-argument method for comparison. The proof checks the three-argument version. Its extra parameter, `totals`, lets the loop invariant refer to the expected count after each iteration.

Run these commands from the repository root with the .NET 10 SDK.

```sh
dotnet tool restore
dotnet build LoopDemo -c Release
dotnet prove LoopDemo/bin/Release/net10.0/LoopDemo.dll
```

Expect `CountsExactly` to pass. The proof considers all inputs where `totals` satisfies the running total rule in `Prove.Assume`. The [annotation methods](Prove.cs) are markers for DotNetProve, so use `dotnet prove` to check the result.

Now change just the condition in the `for` loop. Leave the rule in `CountsExactly` alone.

```diff
- if (a[i] > limit)
+ if (a[i] >= limit)
```

Build and run the check again. Expect `FAIL CountsExactly` and exit code 1. When the loop reaches `5`, it counts a second value. The running total is still `1`, so the invariant no longer holds.
