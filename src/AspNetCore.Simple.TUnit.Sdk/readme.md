# AspNetCore.Simple.TUnit.Sdk

[![Build](https://github.com/RenePeuser/AspNetCore.Simple.MsTest.Sdk/actions/workflows/build-and-publish.yml/badge.svg)](https://github.com/RenePeuser/AspNetCore.Simple.MsTest.Sdk/actions/workflows/build-and-publish.yml)
[![NuGet](https://img.shields.io/nuget/v/AspNetCore.Simple.TUnit.Sdk.svg)](https://www.nuget.org/packages/AspNetCore.Simple.TUnit.Sdk/)
[![Downloads](https://img.shields.io/nuget/dt/AspNetCore.Simple.TUnit.Sdk.svg)](https://www.nuget.org/packages/AspNetCore.Simple.TUnit.Sdk/)
[![.NET 10](https://img.shields.io/badge/.NET-10-purple)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-Apache%202.0-blue)](License.txt)

> **API snapshot testing for ASP.NET Core with TUnit.**
> Add a JSON file. A test appears. When it fails, you get the exact diff, the full HTTP context and a ready-to-run `curl`.
> Every failure carries context (`because`), guidance (`fix`) and, on request, structured output for AI assistants.

> **Coming soon:** XML APIs (`.xml` snapshots) and `multipart/form-data` uploads (`AcceptsMultipart`) - already available in the MSTest package, in this package with the next release.

## Requirements

- **TUnit** (`TUnit` 1.x, runs on Microsoft.Testing.Platform).
- .NET 10, an ASP.NET Core API (minimal API or controllers).

## Install

```sh
dotnet add package AspNetCore.Simple.TUnit.Sdk
```

The test project is a TUnit project (`TUnit` package, `OutputType` Exe). Snapshot files are embedded resources:

```xml
<ItemGroup>
  <EmbeddedResource Include="**\*.json" Exclude="bin\**\*;obj\**\*;appsettings*.json" />
</ItemGroup>
```

## Setup

Start the API once per test assembly with assembly hooks. `ApiTestBase<TStartup>` registers everything the
asserts need, there is nothing else to wire up:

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
    private static ApiTestBase<Program> _apiTestBase = null!;

    protected static HttpClient Client { get; private set; } = null!;

    internal static void AssemblyInitialize()
    {
        _apiTestBase = new ApiTestBase<Program>("Development", (services, configuration) =>
        {
            // only your own overrides and test doubles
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

## First test

```csharp
public sealed class UserTests : ApiTestBase
{
    [Test]
    [DynamicRequestLocator]   // one test per JSON file in the Requests folder
    public Task Should_Create_User(string useCase) =>
        Client.AssertPostAsync<UserResponse>("api/v1/users", useCase, useCase);
}
```

The same test with the fluent API. It reads like the endpoint contract it verifies:

```csharp
[Test]
[DynamicRequestLocator]
public Task Should_Create_User(string useCase) =>
    Client.AssertPost("api/v1/users")
          .AcceptsFromEmbeddedJson(useCase)
          .Produces<UserResponse>(HttpStatusCode.OK)
          .ExpectedResponseFromEmbeddedJson(useCase)
          .ExecuteAsync();
```

Fluent chains must end with `await ... .ExecuteAsync()` (or `return`). The bundled analyzer reports a chain that is
not executed as a build error.

## Documentation

This package shares its engine with `AspNetCore.Simple.MsTest.Sdk`. The assert API (`Client.Assert*`, the fluent
chain, `DynamicRequestLocator`, snapshot files, `TestSdkSettings`, failure output) is identical, only the test
attributes differ (`[Test]` / `[Test]` instead of `[TestMethod]`). The complete guide, with all failure types and
settings, is the
[main README](https://github.com/RenePeuser/AspNetCore.Simple.MsTest.Sdk#readme).

The package also ships a Claude Code skill (`aspnetcore-simple-tunit-sdk`) that is copied into your repository's
`.claude/skills` folder on build.
