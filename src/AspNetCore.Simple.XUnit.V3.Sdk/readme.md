# AspNetCore.Simple.XUnit.V3.Sdk

[![Build](https://github.com/RenePeuser/AspNetCore.Simple.MsTest.Sdk/actions/workflows/build-and-publish.yml/badge.svg)](https://github.com/RenePeuser/AspNetCore.Simple.MsTest.Sdk/actions/workflows/build-and-publish.yml)
[![NuGet](https://img.shields.io/nuget/v/AspNetCore.Simple.XUnit.V3.Sdk.svg)](https://www.nuget.org/packages/AspNetCore.Simple.XUnit.V3.Sdk/)
[![Downloads](https://img.shields.io/nuget/dt/AspNetCore.Simple.XUnit.V3.Sdk.svg)](https://www.nuget.org/packages/AspNetCore.Simple.XUnit.V3.Sdk/)
[![.NET 10](https://img.shields.io/badge/.NET-10-purple)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-Apache%202.0-blue)](License.txt)

> **API snapshot testing for ASP.NET Core with xUnit v3.**
> Add a JSON file. A test appears. When it fails, you get the exact diff, the full HTTP context and a ready-to-run `curl`.
> Every failure carries context (`because`), guidance (`fix`) and, on request, structured output for AI assistants.

> **Coming soon:** XML APIs (`.xml` snapshots) and `multipart/form-data` uploads (`AcceptsMultipart`) - already available in the MSTest package, in this package with the next release.

## Requirements

- **xUnit v3** (`xunit.v3`). xUnit v2 (`xunit`) is **not** supported.
- .NET 10, an ASP.NET Core API (minimal API or controllers).

## Install

```sh
dotnet add package AspNetCore.Simple.XUnit.V3.Sdk
```

The test project is an xUnit v3 project (`xunit.v3`, `OutputType` Exe). Snapshot files are embedded resources:

```xml
<ItemGroup>
  <EmbeddedResource Include="**\*.json" Exclude="bin\**\*;obj\**\*;appsettings*.json" />
</ItemGroup>
```

## Setup

Start the API once per test assembly with an assembly fixture. `ApiTestBase<TStartup>` registers everything the
asserts need, there is nothing else to wire up:

```csharp
[assembly: AssemblyFixture(typeof(ApiHostFixture))]

public sealed class ApiHostFixture : IDisposable
{
    public ApiHostFixture() => ApiTestBase.AssemblyInitialize();
    public void Dispose() => ApiTestBase.AssemblyCleanup();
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
    [Theory]
    [DynamicRequestLocator]   // one test per JSON file in the Requests folder
    public Task Should_Create_User(string useCase) =>
        Client.AssertPostAsync<UserResponse>("api/v1/users", useCase, useCase);
}
```

The same test with the fluent API. It reads like the endpoint contract it verifies:

```csharp
[Theory]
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
attributes differ (`[Fact]` / `[Theory]` instead of `[TestMethod]`). The complete guide, with all failure types and
settings, is the
[main README](https://github.com/RenePeuser/AspNetCore.Simple.MsTest.Sdk#readme).

The package also ships a Claude Code skill (`aspnetcore-simple-xunit-v3-sdk`) that is copied into your repository's
`.claude/skills` folder on build.
