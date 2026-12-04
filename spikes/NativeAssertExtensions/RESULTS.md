# Spike: native `Assert.That.*` in MSTest, xUnit v3 and NUnit

Date: 2026-12-04. SDK 10.0.404, C# 14. Packages: MSTest 4.5.3, xunit.v3 4.0.3 (+ xunit.runner.visualstudio 4.0.1),
NUnit 5.0.0 (+ NUnit3TestAdapter 6.4.0), Microsoft.NET.Test.Sdk 18.12.0.

## Setup

- `SpikeAssertions`: neutral core (no test framework reference). `AssertThat` holds the logic and the
  AI/human output exactly once. `Failure.Factory` (`Func<string, Exception>`) is the only seam to a framework.
- Each framework project has an `Adapter.cs` (what the future package would contribute): the entry point plus
  a `[ModuleInitializer]` that sets the native exception type.

## Results

| Question | MSTest | xUnit v3 | NUnit 5 |
|---|---|---|---|
| `Assert.That.IsTrue(...)` compiles | ✅ (classic extension method on MSTest's `Assert.That`) | ✅ **C# 14 static extension property** | ❌ **CS0119** (see below) |
| Fallback entry | not needed | not needed | ✅ `Assert.Expect.IsTrue(...)` (static extension property) |
| Native asserts still usable side by side | ✅ | ✅ `Assert.True/Equal/Contains` | ✅ `Assert.That(x, Is.EqualTo(2))` |
| Exception type = native | ✅ `AssertFailedException` | ✅ `XunitException` | ✅ `AssertionException` |
| Runner reports **Failed** (not Error) | ✅ | ✅ `[FAIL]` | ✅ |
| Message reaches the runner unchanged | ✅ | ✅ | ✅ |
| Message byte-identical in all three | ✅ (asserted against `AssertThat.Message(...)`) | ✅ | ✅ |
| Forwarder code needed | yes, one per assert (→ source generator) | **none**, core instance returned directly | none |

NUnit attempt A (`dotnet build Spike.NUnit -p:SpikeNUnitThat=true`):

```
Spike.NUnit\AttemptA_That.cs(22,16): error CS0119: 'Assert.That(bool, NUnitString, string)' is a method, which is not valid in the given context
```

Member lookup finds NUnit's own `That(...)` methods first; the extension property is never considered.
This is a language rule, not a configuration issue, so there is no workaround under the name `That` on NUnit's `Assert`.

### Uniform entry on all three

A static extension property with a name none of the frameworks uses (`Expect` in the spike) works on
**MSTest, xUnit and NUnit**: `Assert.Expect.IsTrue(...)` compiles and passes everywhere
(MSTest 4/4, xUnit 5/5, NUnit 4/4). MSTest/xUnit can offer `Assert.That.*` in addition.

Why `Assert.That` cannot be forced onto NUnit: one identifier cannot be both NUnit's `That(...)` methods and a
property. The only theoretical hack (shadowing NUnit's `Assert` with a generated type whose `That` is a delegate
property with extension methods) breaks NUnit's own `Assert.That` overloads, generics and caller-expression
messages. Not recommended.

## Findings for the real refactor

1. **The API is identical in MSTest and xUnit:** `Assert.That.XYZ(...)`. **NUnit needs a different second word**
   (`Assert.Expect.XYZ(...)` works; the final name is still open).
2. **Output and failure semantics are identical everywhere**; only the exception type differs, via one `Func`.
3. **xUnit needs no forwarders at all.** MSTest needs one per assert (136) → generate them with a source generator.
   With the extension property, the stack trace even skips the adapter frame (xUnit/NUnit show only core + test).
4. **Registration risk:** a `[ModuleInitializer]` in a *package* assembly only runs once that assembly is loaded.
   If a test only touches core types (e.g. the HTTP fluent API), the adapter may never load and the neutral
   fallback exception would be thrown. The real design needs robust discovery (e.g. the core looks up the
   adapter via a known assembly name / assembly attribute), plus a must-fail test that uses only the HTTP API.
5. **CI impact:** xunit.v3 4.x runs on Microsoft.Testing.Platform. With the .NET 10 SDK, `dotnet test` in VSTest
   mode fails ("Testing with VSTest target is no longer supported..."). The spike runs the test exe directly
   (`dotnet Spike.Xunit/bin/Debug/net10.0/Spike.Xunit.dll`). The repo's pipeline (`dotnet test` on the .sln) must
   either switch to the new MTP mode of `dotnet test` (global.json `test.runner`) or run xUnit projects separately.

## Reproduce

```bash
cd spikes/NativeAssertExtensions
dotnet test Spike.MSTest
dotnet test Spike.NUnit
dotnet build Spike.Xunit && dotnet Spike.Xunit/bin/Debug/net10.0/Spike.Xunit.dll
dotnet build Spike.NUnit -p:SpikeNUnitThat=true   # attempt A: expected CS0119
SPIKE_DEMO=1 dotnet test Spike.NUnit              # shows a real failure as reported by the runner
```
