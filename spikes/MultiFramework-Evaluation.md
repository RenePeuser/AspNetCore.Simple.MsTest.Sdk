# Evaluation: one SDK for MSTest, xUnit and NUnit

Status: **evaluation / info collecting** (2026-12-04). Nothing here is final; the refactor itself has not started.
Spike details and reproduction steps: [`NativeAssertExtensions/RESULTS.md`](NativeAssertExtensions/RESULTS.md).

## Goal

Today `AspNetCore.Simple.MsTest.Sdk` only works with MSTest (it references `MSTest.TestFramework`).
xUnit and NUnit users should get the same SDK **natively**, without MSTest being pulled in.

## Decisions so far

| Topic | Decision |
|---|---|
| Architecture | Framework-neutral core + one thin package per framework |
| Existing package | `AspNetCore.Simple.MsTest.Sdk` stays first-class, unchanged for existing users (never "obsolete") |
| Package names | Follow the existing pattern (framework in the middle): `AspNetCore.Simple.MsTest.Sdk`, `AspNetCore.Simple.Xunit.Sdk` (spelled **Xunit**), `AspNetCore.Simple.NUnit.Sdk` |
| Core project | `AspNetCore.Simple.Test.Sdk`, **internal** (not on nuget.org), `IsPackable=false`, `IsTestProject=false` |
| Core design | Real standalone DLL, neutral namespace, framework-neutral extension points, so it **can be published later** without a breaking change (e.g. so others can build their own engine) |
| xUnit version | xUnit **v3 only** |
| Publishing | Xunit/NUnit packages: pack + smoke-test in CI, **publish later** |
| Tests | API test projects (MinimalApi.Test, Controllers.Test) mirrored for xUnit and NUnit as **real copies**; Core.Test stays MSTest + a small contract test set per framework |
| Asserts | **All** custom asserts in every framework, with **byte-identical output**. Their value is the output optimized for AI agents *and* humans (problem / because / fix / test info / diff), not the check itself |

## Key insight: why every assert matters

Native `Assert.True(false)` in xUnit prints `Assert.True() Failure`.
Our asserts print a structured, actionable report that both humans and AI agents can act on.
So even `IsTrue`, `Contains` and so on are not duplicates of the framework asserts.

## Spike results (C# 14 static extension members)

| | MSTest | xUnit v3 | NUnit 5 |
|---|---|---|---|
| `Assert.That.IsTrue(...)` | ✅ | ✅ static extension property | ❌ CS0119: NUnit's `That(...)` methods win member lookup |
| `Assert.Expect.IsTrue(...)` (uniform placeholder name) | ✅ | ✅ | ✅ |
| Native exception type, runner reports **Failed** | ✅ | ✅ | ✅ |
| Byte-identical message | ✅ | ✅ | ✅ |
| Forwarder code | one per assert (→ source generator) | none | none |

Consequences:
- One implementation in the core; per framework only the exception type differs (`Func<string, Exception>`).
- `Assert.That.*` is impossible on NUnit's `Assert` (a language rule, not configuration).
- A uniform second word on `Assert` (placeholder `Expect`) works on all three; MSTest/xUnit can offer `Assert.That.*` in addition.

## NUnit-native alternative (not yet spiked)

NUnit officially extends via **custom constraints**, and its docs show C# 14 `extension(Is)` / `extension(ConstraintExpression)`
(https://docs.nunit.org/articles/nunit/extending-nunit/Custom-Constraints.html):

```csharp
Assert.That(ok,       Is.TrueBecause("...").Fix("..."));
Assert.That(response, Is.ObjectsEqualTo(expected).Because("...").Fix("..."));
Assert.That(user,     Is.Not.Null.And.ObjectsEqualTo(expected));
```

- Pros: 100 % idiomatic for NUnit, gets `Is.Not`, `.And` and `Assert.Multiple` for free.
- Cons: a different shape from MSTest/xUnit, more work (each assert becomes a constraint), and some asserts fit poorly (`Fail`, `Throws`).
- Open: does NUnit pass our output through unchanged, or prepend its own `Assert.That(...)` line? A custom `ConstraintResult` should allow writing the message ourselves → needs a one-test spike.
- Possible combination: `Assert.<Word>.*` as the uniform way, plus NUnit constraints for the most important asserts.

## Risks found

1. **Adapter registration:** a `[ModuleInitializer]` in a package assembly only runs once that assembly is loaded.
   A test that only uses core types (e.g. the HTTP fluent API) may never load it → the neutral fallback exception is thrown.
   Needs robust discovery (known assembly name / assembly attribute) plus a must-fail test that uses only the HTTP API.
2. **CI:** xunit.v3 4.x runs on Microsoft.Testing.Platform; with the .NET 10 SDK, VSTest-mode `dotnet test` fails.
   The pipeline must switch to the MTP mode of `dotnet test` (global.json `test.runner`) or run xUnit projects separately.
3. **Namespace move:** core types (e.g. `client.AssertGet()`) move to a neutral namespace; existing MsTest users need a
   compatibility path (e.g. an automatic `global using` shipped by the package).
4. **Analyzers:** they find the fluent builders via the hardcoded name `AspNetCore.Simple.MsTest.Sdk.FluentBuilderAttribute`,
   and `PublicNamespace.Contract.Tests` assumes one assembly with one namespace; both must move together.

## MSTest coupling inventory (current package)

- ~95 `throw new AssertFailedException` + 3 `Fail` overloads + 2 `catch (AssertFailedException)` → one failure abstraction
- 136 public methods with the `this Assert` receiver (`AssertThat`, `AssertObjectExtensions`)
- 4 attributes: `SnapshotTestMethodAttribute` (`TestMethodAttribute`), `DynamicRequestLocator`, `StaticRequestLocator`,
  `EnumTestCase<T>` (`ITestDataSource`); ~95 % of their logic is framework-neutral reflection
- `TestSdkSettings.TestMethodAttribute = "[TestMethod]"` (TestCreator default)
- No real `TestContext` usage (`TestContextHelper` only resolves class names from caller paths); output goes to `Console` via `LogAction`

## Open questions

1. **The second word for the uniform entry**: `Assert.Expect.*`, `Assert.Clearly.*`, `Assert.Ensure.*`, `Assert.Verify.*`, …
   (a member of `Assert`, not a new class, so the shitstorm risk is lower; `Assert` stays familiar)
2. **NUnit**: uniform entry only, constraints only, or both?
3. **Lightweight assertion packages without web dependencies** (the current package pulls ASP.NET Core, Roslyn,
   Asp.Versioning, ...): wanted as 3 packages (one per framework), planned *after* the refactor; the core keeps the
   asserts in an area without web dependencies to prepare for that.
4. **Brand / prefix** for all packages: discussed `Rp.` (not reservable: `RP.SpecFlow` already exists on nuget.org;
   IDs are case-insensitive), `Peuser.`, a fantasy brand, or a Microsoft-style family (`<Prefix>.Testing.MSTest`,
   `<Prefix>.AspNetCore.Testing.MSTest`). Microsoft's convention: general → specific, integration target as suffix,
   `MSTest` capitalization. Legal: a fantasy name is fine as long as it doesn't clash with a registered trademark
   (check TMview / DPMA, Nice classes 9/42).

## Next steps (proposal)

1. Decide the open questions above (at least 1 and 2).
2. Optional one-test spike: NUnit custom constraint output.
3. Write the refactor plan: internal core → MsTest package on top → Xunit/NUnit packages → mirrored test projects → CI (3 packs, 3 smoke tests, "no MSTest in the asset graph" check for Xunit/NUnit).
