# DotNetProve demo

Can you prove that nobody can open a document in another tenant? Yes. Just deny everyone access.

These C# examples use [DotNetProve](https://github.com/OnurGumus/DotNetProve) to check one rule as the access policy grows. If we grant access, the user and the document must belong to the same tenant.

```csharp
return !allowed || user.TenantId == doc.TenantId;
```

## Run the examples

You'll need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The [tool manifest](.config/dotnet-tools.json) pins DotNetProve 0.1.8 locally.

```sh
git clone https://github.com/VenyaBrodetskiy/DotNetProveDemo.git
cd DotNetProveDemo
dotnet tool restore
dotnet build
dotnet prove Proofs/bin/Debug/net10.0/Proofs.dll
```

**Expect five checks to pass and three to fail.** The last command exits with code 1 because the demo includes the bugs alongside the fixes. The build itself should succeed.

[App](App) contains the access checks. [Proofs](Proofs) references App and keeps the rules in a separate project. DotNetProve reads the compiled code for each method marked with [`[Prove]`](Proofs/ProveAttribute.cs) and asks Z3 whether any input can make it return `false`. The exact values in a counterexample may vary.

## Can an admin open another customer's document?

[Access.cs](App/Access.cs) · [AccessProofs.cs](Proofs/AccessProofs.cs)

- `AdminShortcutIsolation` fails. An admin gets in before we compare tenant IDs.
- `TenantIsolation` passes. Owners and admins both go through the tenant check.
- `OwnerAccess` passes. Owners can open their own documents within their tenant, even without admin rights.
- `AdminAccess` passes. Admins can open documents within their tenant, even if someone else owns them.

## What happens when we add ReadAll?

[Document access](App/Documents/Access.cs) · [Roles and permissions](App/Documents/Models.cs) · [DocumentAccessProofs.cs](Proofs/DocumentAccessProofs.cs)

An auditor needs to read documents across departments within one company. Both versions check for suspended users, archived documents, invalid tenant IDs and confidential documents. The only difference is where we check `ReadAll`.

- `ReadAllShortcutIsolation` fails. A user with `ReadAll` can open a document in another tenant.
- `DocumentTenantIsolation` passes. We compare tenant IDs before checking `ReadAll`.

Both checks call the same `CheckIsolation` method. It builds a user and a document from the inputs and checks the original rule. It never mentions `ReadAll`.

## What if we deny everyone access?

[IncompleteSpecification.cs](App/IncompleteSpecification.cs) · [IncompleteSpecificationProofs.cs](Proofs/IncompleteSpecificationProofs.cs)

- `DenyAllIsolation` passes. Nobody can open another tenant's document.
- `DenyAllOwnerAccess` fails. Even the owner can't open their own document.

A proof covers the rule you wrote within [what DotNetProve can model](https://github.com/OnurGumus/DotNetProve#how-it-works). That's why [AccessProofs.cs](Proofs/AccessProofs.cs) also checks who should get in.

## Optional demo with Microsoft Code Contracts

[AccessDemo/Access.cs](AccessDemo/Access.cs) puts the same isolation rule directly inside the two versions of the admin example using `Contract.Ensures`. Run these commands from the repository root after restoring the tool.

```sh
cd AccessDemo
dotnet build -p:DefineConstants=CONTRACTS_FULL -o proof
dotnet prove proof/AccessDemo.dll
```

`CONTRACTS_FULL` keeps the contract calls in the DLL so DotNetProve can read them. **Use this build for verification only.** The separate `Proofs` project above doesn't need this flag.

This run has two checks of its own. `CanAccess` fails for an admin in another tenant and `CanAccessFixed` passes. Exit code 1 is expected here too.

## Optional loop demo

How many values in an array are above a given limit? [LoopDemo](LoopDemo) shows what it took to prove the exact count and how to break the proof by changing `>` to `>=`. This is a separate Release build. It doesn't affect the eight access checks above.
