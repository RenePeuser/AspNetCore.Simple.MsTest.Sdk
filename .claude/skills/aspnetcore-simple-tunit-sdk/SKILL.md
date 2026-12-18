---
name: aspnetcore-simple-tunit-sdk
description: How to write and fix ASP.NET Core API tests with the NuGet package AspNetCore.Simple.TUnit.Sdk (TUnit). Use when a test project references this package, or when writing, reviewing or debugging API snapshot tests, Client.AssertGet/Post/Put/Patch/Delete/Query calls, the fluent assert chain, DynamicRequestLocator, JSON snapshot files, or Assert.Expect with because/fix.
---

# AspNetCore.Simple.TUnit.Sdk (TUnit)

API snapshot testing for ASP.NET Core. A test calls the real endpoint through an `HttpClient`, validates the call
against the endpoint's metadata and compares the complete HTTP response (status, headers, body) with a JSON snapshot
file. A failure prints a structured diff, the HTTP context and a ready-to-run `curl`.

This skill is shipped inside the NuGet package and always matches the package version you reference.
Failure types, settings and the `Assert.Expect` list: [REFERENCE.md](REFERENCE.md).

## Rules that prevent most mistakes

1. **Never hand-write response snapshots.** Run the test once with `writeResponse: true` (or `.WriteSnapshot()` in the
   fluent chain, or `TestSdkSettings__WriteResponse=true`), review the written file in the diff, then remove the flag.
   Snapshot writing only works in Debug builds.
2. **Fluent chains end with `await ... .ExecuteAsync()`.** Without it nothing is sent and the test passes silently;
   the analyzer reports `MSTESTSDK001` (chain without terminal) or `MSTESTSDK002` (terminal not awaited) as build error.
   Keep the `await`/`return`. (The `MSTESTSDK` prefix is historic, the analyzer is part of this package too.)
3. **Never edit a snapshot to make a failing test green** unless the API change is intended. A diff is a contract
   change: decide first whether the code or the snapshot is wrong.
4. **Volatile values (ids, timestamps, guids) are ignored, not snapshotted**: `.IgnoreProperty(p => p.Id)`,
   `differenceFilter:` / `differenceFunc:` per assert, or `settings.DifferenceFunc` globally.
5. **Reference snapshot files by short name** (`"CreateUser.json"`). The sdk picks the file in the namespace of the
   test; qualify only when two files collide (`"Persons.Requests.SonGoku.json"`).
6. **Do not change `TestSdkSettings` inside a test** (TUnit runs all tests in parallel). Per-test deviations go
   through the per-assert parameters.

## Setup

```sh
dotnet add package AspNetCore.Simple.TUnit.Sdk
```

The test project is a TUnit project (`TUnit` package, `OutputType` Exe; run it with `dotnet run` or the built exe). Snapshot files are **embedded resources**:

```xml
<ItemGroup>
  <EmbeddedResource Include="**\*.json" Exclude="bin\**\*;obj\**\*;appsettings*.json" />
  <EmbeddedResource Include="**\*.txt"  Exclude="bin\**\*;obj\**\*" />
</ItemGroup>
```

Start the API once per test assembly with **assembly hooks** (the counterpart of MSTest's `AssemblyInitialize`).
`ApiTestBase<TStartup>` registers everything the asserts need:

```csharp
public static class ApiHostFixture
{
    [Before(Assembly)]
    public static void Start(AssemblyHookContext context) => ApiTestBase.AssemblyInitialize();

    [After(Assembly)]
    public static void Stop(AssemblyHookContext context) => ApiTestBase.AssemblyCleanup();
}

public abstract class ApiTestBase
{
    private static ApiTestBase<Program> _apiTestBase = null!;   // Program (minimal API) or Startup

    protected static HttpClient Client { get; private set; } = null!;

    internal static void AssemblyInitialize()
    {
        _apiTestBase = new ApiTestBase<Program>("Development", (services, configuration) =>
        {
            // only your own overrides and test doubles; optionally:
            // services.AddAssertableHttpClient(configuration, settings => settings.DifferenceFunc = ...);
        });
        Client = _apiTestBase.CreateClient();
    }

    internal static void AssemblyCleanup()
    {
        _apiTestBase.Dispose();
        Client.Dispose();
    }
}
```

Test classes derive from `ApiTestBase`. Own `WebApplicationFactory<T>` instead? Call
`services.AddAssertableHttpClient(context.Configuration, settings => { ... })` in `ConfigureServices` of that host and
keep the factory alive for the whole run. A missing registration is reported by the first assert as
`MISSING REGISTRATION`.

## Writing a test

Classic API (`AssertGetAsync<T>`, `AssertPostAsync<T>`, ...; every method also has an `...AsErrorAsync<T>` twin for
error responses and POST/PUT/PATCH/DELETE a no-content variant without `<T>`):

```csharp
public sealed class UserTests : ApiTestBase
{
    [Test]
    public Task Should_Create_User() =>
        Client.AssertPostAsync<UserResponse>("api/v1/users", "CreateUser.json", "CreateUser.json");
    //                                        url             request file       expected response file
}
```

Fluent API, mirrors the endpoint metadata (`MapPost` / `Accepts` / `Produces`):

```csharp
[Test]
public Task Should_Create_User() =>
    Client.AssertPost("api/v1/users")
          .AcceptsFromEmbeddedJson("CreateUser.json")            // POST/PUT/PATCH/QUERY only, once
          .Produces<UserResponse>(HttpStatusCode.OK)             // status + response type
          .ExpectedResponseFromEmbeddedJson("CreateUser.json")
          .IgnoreProperty(p => p.Id)                             // only after ExpectedResponse...
          .ExecuteAsync();
```

- Entry points: `AssertGet`, `AssertPost`, `AssertPut`, `AssertPatch`, `AssertDelete`, `AssertQuery`, `AssertOptions`.
  GET and DELETE have no body: `AssertGet(url).Accepts(...)` does not compile, by design.
- Input shapes: object (`Accepts(obj)`), raw json (`AcceptsFromJsonString`), embedded file (`AcceptsFromEmbeddedJson`);
  the same trio exists for `ExpectedResponse...`.
- `WithParameter(s)` fills `$Name$` placeholders in the json, `WithQueryParameter` (url-encoded), `WithHeader`,
  `WithBearerToken` / `WithoutAuthorization` (this request only).
- Comparison config: `IgnoreProperty`, `IgnorePaths`, `IgnoreDifferencesWhere`, `FilterDifferences`, `FilterResponse`,
  `WriteSnapshot`.
- `Produces(HttpStatusCode.X)` without `<T>` asserts only the status. The route is still validated: a misspelled url or
  wrong verb is "endpoint not found", not a green 404.
- Error responses: use the classic `AssertPostAsErrorAsync<T>()` family; the fluent error chain is not available yet.

### One test per file

Both attributes feed a `[Test]` with parameters; the first parameter is the request file name / the enum value:

```csharp
[Test]
[DynamicRequestLocator]                 // one test case per file in the Requests folder
public Task Should_Create_User(string useCase) =>
    Client.AssertPostAsync<UserResponse>("api/v1/users", useCase, useCase);

[Test]
[EnumTestCase<Status>()]                // one test case per enum value
public Task Should_Handle_Status(Status status) { ... }
```

Adding a case means adding a request file (and recording its response). Defaults: folders `Requests` / `Responses`
(`TestSdkSettings.RequestFolderName` / `ResponseFolderName`).

### Flaky or eventually consistent calls

```csharp
[Test]
[SnapshotRetry(3)]                   // up to 3 attempts while snapshots are written
public Task Should_Eventually_Be_Consistent() => Client.AssertGetAsync<Response>("api/eventual", "Response.json");
```

The retries apply while snapshots are written; otherwise the test runs once. Do not use retries to hide a real race.

### Parallelism

TUnit runs **all** tests in parallel, also the tests of one class. Tests that share state (a snapshot file, a database,
a global option) need `[NotInParallel("someKey")]`: tests with the same key run one after the other, tests without it
keep running in parallel. `[NotInParallel]` without a key runs the test alone.

## Assert.Expect: assertions with because / fix

`Assert.Expect` extends TUnit's `Assert` (namespace `AspNetCore.Simple.TUnit.Sdk`, imported by the package):

```csharp
Assert.Expect.IsTrue(user.IsActive,
                   because: "Active users get full access",
                   fix: "Activate the account before the call");
```

Every assertion requires `because` (why it must hold) and `fix` (what to do when it does not). Write both for the
next reader (human or AI); never pass empty text. The failure output includes file, line, the captured expression,
values and these two texts. Available categories: boolean, null, equality, type, numeric, tolerance, string,
collection, exception (`Throws*`/`DoesNotThrow*`, sync and `...Async`), date/time, `ObjectsAreEqual` (deep diff with
`MemberPath`), `Fail`. Full list: [REFERENCE.md](REFERENCE.md). TUnit's own asserts (`await Assert.That(x).IsEqualTo(y)`) stay
available next to it. The entry is `Assert.Expect` and not `Assert.That`, because TUnit's `Assert.That(...)` is a method (CS0119).

## When a test fails

1. Read the header of the failure: it names the failure type (snapshot mismatch, schema mismatch, status code, endpoint
   not found, response type, assert method). Each type has a different cause, see [REFERENCE.md](REFERENCE.md).
2. Reproduce with the printed `curl`.
3. Decide: bug in the API (fix the code) or intended contract change (re-record with `writeResponse: true`, review the
   diff of the snapshot file, remove the flag).
4. For machine-readable failures set `TestSdkSettings__OutputMode=Ai` (JSON) or `Hybrid` (text + JSON). This covers `Assert.Expect.*` with because/fix too (JSON fields: `errorCode`, `problem`, `details`, `because`, `suggestedFix`).

## Do not

- Do not catch assertion exceptions or wrap asserts in `try/catch` to keep a test green.
- Do not leave `writeResponse: true` / `.WriteSnapshot()` committed; a forgotten `WriteSnapshot()` is reported in
  Release builds (`MSTESTSDK003`).
- Do not share one mutable `HttpClient` configuration between parallel tests; use `WithBearerToken` per request or
  create a further client from the host.
- Do not skip endpoint validation to get a test green (`skipEndpointValidation`); use it only for routes that are
  deliberately not registered.
