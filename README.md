# DotNetProve demo

Can you prove that nobody can open a document in another tenant? Yes. Just deny everyone access.

These three C# examples use [DotNetProve](https://github.com/OnurGumus/DotNetProve) to show what that proof buys you and which bug it misses. Each example includes both the broken and the corrected code.

## Run all three examples

You'll need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The [tool manifest](.config/dotnet-tools.json) pins DotNetProve 0.1.8 locally.

```sh
git clone https://github.com/VenyaBrodetskiy/DotNetProveDemo.git
cd DotNetProveDemo
dotnet tool restore
dotnet build
dotnet prove bin/Debug/net10.0/DotNetProveDemo.dll
```

**Expect four proofs and three failures.** The last command exits with code 1 because the three bugs are intentional. The build itself should succeed.

DotNetProve looks for methods marked with [`[Prove]`](ProveAttribute.cs). It reads the compiled code and asks Z3 whether any allowed input makes a check return `false`. A proof applies within the [supported model](https://github.com/OnurGumus/DotNetProve#how-it-works). A skip or timeout leaves the question open.

## 1. [Does adding one always give a larger number?](Examples/01-IntegerOverflow.cs)

- `NextIncreases` fails at `int.MaxValue`. In unchecked arithmetic, adding one wraps to `int.MinValue`.
- `NextLongIncreases` passes for every `int`. The cast happens **before** the addition.

Try changing `(long)n + 1` to `(long)(n + 1)`. Rebuild, then run just that check.

```sh
dotnet build
dotnet prove bin/Debug/net10.0/DotNetProveDemo.dll --only NextLongIncreases
```

## 2. [Can admins cross tenant boundaries?](Examples/02-TenantIsolation.cs)

- `TenantIsolation` passes. If the method grants access, the user and document belong to the same tenant.
- `AdminShortcutIsolation` fails. An admin can open another tenant's document. The solver may pick different IDs on your machine.

## 3. [What if we deny everyone access?](Examples/03-IncompleteSpecification.cs)

- `DenyAllIsolation` passes. No user can open another tenant's document.
- `DenyAllOwnerAccess` fails. Even the owner can't open their own document.
- `OwnerAccess` passes with the original implementation from example 2.

The first rule only says when to deny access. The second tells us who should get in. What would you add to check that an admin can open a colleague's document in the same tenant?
