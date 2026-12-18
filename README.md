# AspNetCore.Simple.MsTest.Sdk

[![Build](https://github.com/RenePeuser/AspNetCore.Simple.MsTest.Sdk/actions/workflows/build-and-publish.yml/badge.svg)](https://github.com/RenePeuser/AspNetCore.Simple.MsTest.Sdk/actions/workflows/build-and-publish.yml)
[![NuGet](https://img.shields.io/nuget/v/AspNetCore.Simple.MsTest.Sdk.svg)](https://www.nuget.org/packages/AspNetCore.Simple.MsTest.Sdk/)
[![Downloads](https://img.shields.io/nuget/dt/AspNetCore.Simple.MsTest.Sdk.svg)](https://www.nuget.org/packages/AspNetCore.Simple.MsTest.Sdk/)
[![.NET 10](https://img.shields.io/badge/.NET-10-purple)](https://dotnet.microsoft.com/)
[![HTTP QUERY](https://img.shields.io/badge/RFC%2010008-HTTP%20QUERY-green)](https://datatracker.ietf.org/doc/html/rfc10008)
[![License](https://img.shields.io/badge/license-Apache%202.0-blue)](License.txt)

> **API snapshot testing so productive it feels like cheating.**  
> Add a JSON file. A test appears. When it fails, you get the exact diff, full HTTP context, and a ready-to-run `curl`.
>
> **AI-friendly assertions that let your AI assistant fix your tests.**  
> Every failure includes context (`because`), guidance (`fix`), and structured output. Human-readable. AI-parseable.

> **Using xUnit?** The same engine is available as [`AspNetCore.Simple.XUnit.V3.Sdk`](https://www.nuget.org/packages/AspNetCore.Simple.XUnit.V3.Sdk/) for **xUnit v3**. The assert API is identical; only the test attributes differ (`[Fact]` / `[Theory]` instead of `[TestMethod]`).
>
> **Using TUnit?** The same engine is available as [`AspNetCore.Simple.TUnit.Sdk`](https://www.nuget.org/packages/AspNetCore.Simple.TUnit.Sdk/). The assert API is identical; only the test attribute (`[Test]`) and the entry of the sdk asserts differ: `Assert.Expect.XYZ(...)` instead of `Assert.That.XYZ(...)`, because TUnit's own `Assert.That(...)` is a method.

---

```csharp
[TestMethod]
[DynamicRequestLocator]
public Task Should_Create_User(string useCase)
{
    return Client.AssertPostAsync<UserResponse>("api/v1/users", 
                                                useCase, 
                                                useCase);
}
```

The endpoint it verifies (server side):

```csharp
routeBuilder.MapPost("users", (UserRequest user) => Results.Ok(new UserResponse(...)))
            .Accepts<UserRequest>(MediaTypeNames.Application.Json)
            .Produces<UserResponse>(StatusCodes.Status200OK);
```

The same test with the fluent API. It reads like the endpoint contract it verifies:

```csharp
[TestMethod]
[DynamicRequestLocator]
public Task Should_Create_User(string useCase)
{
    return Client.AssertPost("api/v1/users")
                 .AcceptsFromEmbeddedJson(useCase)
                 .Produces<UserResponse>(HttpStatusCode.OK)
                 .ExpectedResponseFromEmbeddedJson(useCase)
                 .ExecuteAsync();
}
```

See [Fluent Assert API](#fluent-assert-api).

---

## Quick Start

### Install

```sh
dotnet add package AspNetCore.Simple.MsTest.Sdk
```

### Minimal setup

Use the SDK's `ApiTestBase<TStartup>` and there is **nothing to wire up** — it registers and initializes
everything the assert extensions need:

```csharp
[TestClass]
public abstract class ApiTestBase
{
    private static ApiTestBase<Program> _apiTestBase = null!;

    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext _)
    {
        // Use Program or Startup as entry point for proper WebApplicationFactory support
        // - Program: for minimal API / top-level statements (Program.cs)
        // - Startup: for traditional Startup.cs class
        _apiTestBase = new ApiTestBase<Program>("Development",
                                                (services,
                                                 configuration) =>
                                                {
                                                    // Only your own overrides / test doubles go here.
                                                    // Nothing SDK-related is required.
                                                });

        Client = _apiTestBase.CreateClient();
    }

    protected static HttpClient Client { get; private set; } = null!;

    [AssemblyCleanup]
    public static void AssemblyCleanup()
    {
        _apiTestBase.Dispose();
        Client.Dispose();
    }
}
```

That's it. `ApiTestBase<TStartup>` calls `services.AddAssertableHttpClient(configuration)` for you — it
registers `IAssertableHttpClient`, the endpoint registry used for validation, the diff engine and the
failure reporters. As soon as the host starts, the static `Assert…Async` extension methods resolve from
that very container - there is nothing else to call.

Global settings (json options, difference filters, output mode, ...) are configured once through
`TestSdkSettings` - see [Configuration via TestSdkSettings](#configuration-via-testsdksettings).

### Bringing your own host? One call

If you don't use `ApiTestBase<TStartup>` — e.g. you have your own `WebApplicationFactory<T>`, a custom
fixture, or a hand-rolled host — register the SDK in that host yourself. It is the only call:

```csharp
[TestClass]
public abstract class ApiTestBase
{
    private static WebApplicationFactory<Program> _factory = null!;

    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext _)
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices((context,
                                           services) =>
                {
                    // The one registration - settings included. Once the host starts,
                    // every static assert resolves from this container.
                    services.AddAssertableHttpClient(context.Configuration, settings =>
                    {
                        settings.DifferenceFunc = GlobalDifferenceFunc;
                        settings.WriteResponse = false;
                    });
                });
            });

        Client = _factory.CreateClient();
    }

    protected static HttpClient Client { get; private set; } = null!;

    [AssemblyCleanup]
    public static void AssemblyCleanup()
    {
        _factory.Dispose();
        Client.Dispose();
    }
}
```

Keep the factory alive for the whole test run - the asserts resolve from its provider on every call.
Forget the registration and the first assert call tells you so instead of failing cryptically:

```text
⚠️  MISSING REGISTRATION

The AssertableHttpClient requires endpoint registration to validate HTTP calls.
Please ensure the sdk is registered in the host under test and the host is started
(ApiTestBase<T> or your own WebApplicationFactory) before the first assert:

  services.AddAssertableHttpClient(configuration, settings => { ... });
```

### First test

```csharp
[TestClass]
public class UserTests : ApiTestBase
{
    [TestMethod]
    public Task Should_Create_User()
    {
        return Client.AssertPostAsync<UserResponse>(
            "api/v1/users",
            "CreateUser.json",
            "CreateUser.json");
    }
}
```

The endpoint behind it (server side, the same contract as in the intro above):

```csharp
routeBuilder.MapPost("users", (UserRequest user) => Results.Ok(new UserResponse(...)))
            .Accepts<UserRequest>(MediaTypeNames.Application.Json)
            .Produces<UserResponse>(StatusCodes.Status200OK);
```

Fluent equivalent. Each chain step mirrors one piece of endpoint metadata:

| Endpoint                                           | Fluent test                                           |
|----------------------------------------------------|-------------------------------------------------------|
| `MapPost("users")`                                 | `AssertPost("api/v1/users")`                          |
| `.Accepts<UserRequest>(...)`                       | `.AcceptsFromEmbeddedJson("CreateUser.json")`         |
| `.Produces<UserResponse>(StatusCodes.Status200OK)` | `.Produces<UserResponse>(HttpStatusCode.OK)`          |
| Response body                                      | `.ExpectedResponseFromEmbeddedJson("CreateUser.json")` |

```csharp
[TestClass]
public class UserTests : ApiTestBase
{
    [TestMethod]
    public Task Should_Create_User()
    {
        return Client.AssertPost("api/v1/users")
                     .AcceptsFromEmbeddedJson("CreateUser.json")
                     .Produces<UserResponse>(HttpStatusCode.OK)
                     .ExpectedResponseFromEmbeddedJson("CreateUser.json")
                     .ExecuteAsync();
    }
}
```

Both styles run the same pipeline and produce the same failure output. The fluent chain additionally
makes the expected status code explicit and is guarded by an analyzer: forgetting `ExecuteAsync()`
is a build error (`MSTESTSDK001`), not a silently passing test.

### Add the JSON snapshot files

Use embedded JSON files for request and expected response.

`CreateUser.json` request:

```json
{
  "Id": 1,
  "Name": "Son",
  "FirstName": "Goku",
  "Age": 99,
  "Emails": [
    {
      "EmailAddress": "alf@gmx.de",
      "Type": "GMX"
    },
    {
      "EmailAddress": "abc@hotmail.de",
      "Type": "Microsoft"
    }
  ]
}
```

`CreateUser.json` response snapshot:

```json
{
  "Content": {
    "Headers": [
      {
        "Key": "Content-Type",
        "Value": [ "application/json; charset=utf-8" ]
      }
    ],
    "Value": {
      "Id": 1,
      "Name": "Son",
      "FirstName": "Goku",
      "Age": 99,
      "Emails": []
    }
  },
  "StatusCode": "OK",
  "Headers": [],
  "TrailingHeaders": [],
  "IsSuccessStatusCode": true
}
```

### Result

Run the test and you get:

- full-response validation
- structured diffs on mismatch
- HTTP context in the failure output
- generated `curl` for instant reproduction

---

## What you get

- **XML APIs** - detected automatically, tested with `.xml` request and snapshot files (MSTest; xUnit v3 / TUnit: coming soon)
- **`multipart/form-data` uploads** - `AcceptsMultipart(form => form.WithFile(...))` (MSTest; xUnit v3 / TUnit: coming soon)
- **HTTP QUERY support** ([RFC 10008](https://datatracker.ietf.org/doc/html/rfc10008)) - Complex queries with request
  body, GET semantics
- Full HTTP response snapshots: status, headers, body, trailing headers
- Precise structured diffs with deep `MemberPath` paths
- Context-specific error headers (Snapshot Mismatch, Schema Mismatch, Status Code, etc.)
- **Clickable file links** in error output - jump directly to failing test line in your IDE
- **Fully qualified class names** - see complete namespace path in test information
- Ready-to-run `curl` output on failures
- Convention-based test discovery with `DynamicRequestLocator`
- Snapshot generation from live traffic
- Snapshot auto-update and ignore strategies
- **`Assert.That.*` AI-friendly assertions** - mandatory `because` / `fix` context on every assertion
- **Roslyn analyzer + code fix shipped in the package** - a dangling fluent chain without
  `ExecuteAsync()` fails the build (`MSTESTSDK001`) instead of passing silently
- Drastically less boilerplate than traditional API tests

---

## Supported HTTP Methods & Content Types

Complete feature matrix showing what's supported out of the box:

### HTTP Methods

| Method                                                                | With Body | Success Response           | Error Response                    |
|-----------------------------------------------------------------------|-----------|----------------------------|-----------------------------------|
| **GET**                                                               | ❌         | ✅ `AssertGetAsync<T>()`    | ✅ `AssertGetAsErrorAsync<T>()`    |
| **QUERY** [RFC 10008](https://datatracker.ietf.org/doc/html/rfc10008) | ✅         | ✅ `AssertQueryAsync<T>()`  | ✅ `AssertQueryAsErrorAsync<T>()`  |
| **POST**                                                              | ✅         | ✅ `AssertPostAsync<T>()`   | ✅ `AssertPostAsErrorAsync<T>()`   |
| **PUT**                                                               | ✅         | ✅ `AssertPutAsync<T>()`    | ✅ `AssertPutAsErrorAsync<T>()`    |
| **PATCH**                                                             | ✅         | ✅ `AssertPatchAsync<T>()`  | ✅ `AssertPatchAsErrorAsync<T>()`  |
| **DELETE**                                                            | ❌         | ✅ `AssertDeleteAsync<T>()` | ✅ `AssertDeleteAsErrorAsync<T>()` |
| **OPTIONS**                                                           | ❌         | ✅ `AssertOptionsAsync()`   | ❌                                 |

**Note**: POST, PUT, PATCH, DELETE also support NoContent (204) variants without `<T>` generic parameter.
`AssertOptionsAsync` compares response AND content headers (`Allow`, `Content-*`); header names are case-insensitive.

### Content Types

| Content Type                          | Request | Response | Snapshot Format | Status              |
|---------------------------------------|---------|----------|-----------------|---------------------|
| **application/json**                  | ✅       | ✅        | `.json` files   | ✅ Full support      |
| **application/xml**                   | ✅       | ✅        | `.xml` files    | ✅ Detected by itself (xUnit v3 / TUnit: coming soon) |
| **multipart/form-data**               | ✅       | N/A      | N/A             | ✅ `AcceptsMultipart` (xUnit v3 / TUnit: coming soon) |
| **application/x-www-form-urlencoded** | ❌       | N/A      | N/A             | ⏳ Planned           |
| **text/plain**                        | ✅       | ✅        | `.txt` files    | ✅ String comparison |

### Features

| Feature                      | Support | Notes                                  |
|------------------------------|---------|----------------------------------------|
| **Request body validation**  | ✅       | JSON snapshots                         |
| **Response body validation** | ✅       | Deep object comparison                 |
| **Status code validation**   | ✅       | Expected vs actual                     |
| **Header validation**        | ✅       | Full HTTP response snapshots           |
| **Query parameters**         | ✅       | URL parameters + parameter replacement |
| **Dynamic parameters**       | ✅       | `$placeholder$` replacement in JSON    |
| **File upload**              | ✅       | `AcceptsMultipart(form => form.WithFile(...))`; `{param}` placeholders are not replaced in form parts |
| **Binary responses**         | ❌       | Text/JSON only                         |
| **Streaming**                | ❌       | Snapshot-based only                    |
| **WebSockets**               | ❌       | HTTP only                              |

**Legend:**

- ✅ = Fully supported
- ⏳ = Planned for future releases
- ❌ = Not supported

**Current focus**: JSON and XML REST APIs (plus multipart uploads) with full snapshot testing support for all standard
HTTP methods including the new QUERY method.

> **XML and multipart/form-data** are available with the MSTest package. For **xUnit v3** and **TUnit** they are
> **coming soon** (the next package release).

### Example: Complete CRUD workflow with QUERY

```csharp
[TestClass]
public class UserApiTests : ApiTestBase
{
    [TestMethod]
    public async Task Complete_User_Lifecycle()
    {
        // CREATE - POST with response
        var created = await Client.AssertPostAsync<User>(
            "api/v1/users",
            "CreateUser.json",
            "CreatedUser.json");
        
        // READ - GET single resource
        await Client.AssertGetAsync<User>(
            $"api/v1/users/{created.Id}",
            "UserDetails.json");
        
        // QUERY - Complex search with body (new RFC 10008 method!)
        await Client.AssertQueryAsync<SearchResults>(
            "api/v1/users/search",
            "SearchRequest.json",
            "SearchResults.json");
        
        // UPDATE - PUT with response
        await Client.AssertPutAsync<User>(
            $"api/v1/users/{created.Id}",
            "UpdateUser.json",
            "UpdatedUser.json");
        
        // PARTIAL UPDATE - PATCH with response
        await Client.AssertPatchAsync<User>(
            $"api/v1/users/{created.Id}",
            "PatchUser.json",
            "PatchedUser.json");
        
        // DELETE - with NoContent (204)
        await Client.AssertDeleteAsync(
            $"api/v1/users/{created.Id}");
    }
}
```

All methods support:

- ✅ Full response snapshots
- ✅ Error scenarios with `AsErrorAsync` variants
- ✅ Dynamic parameter replacement
- ✅ Ignore strategies for dynamic values
- ✅ Endpoint validation against `[ProducesResponseType]`

### XML APIs

The SDK detects XML by itself - from the request payload (`<...`), the `Content-Type` header, the endpoint metadata
(`[Consumes]` / `[Produces]` / `Accepts<T>`) and the input formatters; the response by its `Content-Type`. An XML API is
tested with `.xml` files, never `.json`. Payload and snapshot files hold exactly the XML that is sent and received - the
snapshot is the body only (status and headers stay with `Produces(...)`):

```text
Api/Persons/V1/Create/
├── Requests/CreatePersonFull.xml    <- exactly the XML that is sent
└── Responses/CreatePersonFull.xml   <- exactly the XML body that comes back
```

```csharp
// Fluent: payload and snapshot from XML files
[TestMethod]
public Task Create_Person_From_Xml_Files()
{
    return Client.AssertPost("api/v1/persons")
                 .AcceptsFromEmbeddedJson("CreatePersonFull.xml")           // takes .xml files, too
                 .Produces<Person>(HttpStatusCode.OK)
                 .ExpectedResponseFromEmbeddedJson("CreatePersonFull.xml")
                 .ExecuteAsync();
}

// Native: one line
[TestMethod]
public Task Create_Person_Native()
{
    return Client.AssertPostAsync<Person>("api/v1/persons",
                                          "CreatePersonFull.xml",
                                          "CreatePersonFull.xml");
}

// Inline object (serialized as XML because the API consumes XML) or a raw XML string
[TestMethod]
public Task Raw_Xml_Payload_Is_Sent_As_It_Is()
{
    return Client.AssertPost("api/v1/persons")
                 .AcceptsFromXmlString("<Person><Id>1</Id><Name>Son</Name><FirstName>Goku</FirstName><Age>42</Age><Emails /></Person>")
                 .Produces<Person>(HttpStatusCode.OK)
                 .ExpectedResponse(new Person(1, "Son", "Goku", 42, []))
                 .ExecuteAsync();
}
```

- A file of the wrong format fails **before** the call (when the endpoint declares XML) or **right after** it (by the
  real `Content-Type`), and names the file that fits.
- The comparison runs on the converted JSON, so ignore rules and diffs (`MemberPath`) work exactly as for JSON.
- `writeResponse` records the raw XML body.

### multipart/form-data (file upload)

`AcceptsMultipart` builds the form part by part, in the order given. The `curl` on failures shows it as `--form`.

```csharp
[TestMethod]
public Task File_Field_And_Json_Part_Arrive()
{
    var content = Encoding.UTF8.GetBytes("Hello multipart");

    return Client.AssertPost("api/v1/documents")
                 .AcceptsMultipart(form => form.WithField("description", "Contract")                      // text field
                                               .WithJson("metadata", new DocumentMetadata("legal", ["signed"])) // application/json part
                                               .WithFile("file", content, "hello.txt"))                   // bytes (or a Stream)
                 .Produces<DocumentUploadResponse>(HttpStatusCode.OK)
                 .ExpectedResponse(new DocumentUploadResponse("Contract",
                                                              new DocumentMetadata("legal", ["signed"]),
                                                              [new UploadedFile("file", "hello.txt", "text/plain", content.Length, Sha256Of(content))]))
                 .ExecuteAsync();
}

// A file embedded in the test assembly (the multipart counterpart of AcceptsFromEmbeddedJson)
[TestMethod]
public Task Embedded_File_Arrives()
{
    return Client.AssertPost("api/v1/documents")
                 .AcceptsMultipart(form => form.WithEmbeddedFile("file", "Contract.pdf"))
                 .Produces<DocumentUploadResponse>(HttpStatusCode.OK)
                 .ExecuteAsync();
}
```

| Builder method                                  | Sends                                                              |
|-------------------------------------------------|--------------------------------------------------------------------|
| `WithField(name, value)`                        | a text field (a name may be used more than once)                   |
| `WithJson(name, object)`                        | a part holding the object as JSON                                  |
| `WithFile(name, byte[] / Stream, fileName[, contentType])` | a file part; content type derived from the extension if omitted |
| `WithEmbeddedFile(name, embeddedFileName)`      | a file embedded in the test assembly (`EmbeddedResource`)          |

Limitation: `{param}` placeholders are not replaced in form parts.

> xUnit v3 and TUnit: **coming soon.**

---

## Why this feels different

Most API testing tools make you choose between speed, coverage, and debuggability.

This SDK does not.

It is built around a simple idea:

- **One snapshot validates the whole HTTP response**, not just the body
- **One failure tells you exactly what changed**, down to `content.value.emails[1].type`
- **One pasted `curl` reproduces the problem immediately**
- **One added JSON file creates a new test case automatically**

That combination changes how API testing feels in practice. Less plumbing. More coverage. Faster debugging.

---

## File conventions and folder structure

### Use file names, not full resource paths

Prefer this:

```csharp
"NewUser.json"
```

Not this:

```csharp
"Users.V1.Payloads.NewUser.json"
```

### Context-aware disambiguation

If multiple files with the same name exist in different folders, the SDK prefers the file in the **same namespace** as
your test.

Example structure:

```plaintext
Api/
├─ Persons/
│  └─ Requests/SonGoku.json      ← Test in Persons namespace uses this
├─ Errors/
│  └─ Requests/SonGoku.json
└─ NativeTypes/
   └─ Requests/SonGoku.json
```

When you reference `"Requests.SonGoku.json"` from a test in the `Api.Persons` namespace, the SDK automatically picks
`Api.Persons.Requests.SonGoku.json`.

If needed, you can be more specific:

```csharp
"Api.Persons.Requests.SonGoku.json"  // Fully qualified
"Persons.Requests.SonGoku.json"       // Partial namespace
```

The SDK uses **segment-based matching** to avoid false positives. `"Requests.SonGoku.json"` will not match
`"ErrorRequests.SonGoku.json"` because the dot boundary matters.

This means you get:

- short, readable file references in tests
- automatic disambiguation by context
- explicit paths when you need them
- predictable resolution behavior

### Recommended structure

```plaintext
Api
└─ Users
   └─ V1
      └─ Create
         └─ Status_200_Ok
            ├─ Requests
            │  ├─ ValidUser.json
            │  ├─ AdminUser.json
            │  └─ GuestUser.json
            ├─ Responses
            │  ├─ ValidUser.json
            │  ├─ AdminUser.json
            │  └─ GuestUser.json
            └─ CreateUser_Status_200_OK_Test.cs
```

### Why this structure works well

- `Requests` contains input payloads
- `Responses` contains expected snapshots
- namespace mirrors folder structure
- `DynamicRequestLocator` can discover request files automatically
- adding scenarios stays simple and predictable

Example:

```csharp
namespace Api.Users.V1.Create.Status_200_Ok;

[TestClass]
public class CreateUser_Status_200_OK_Test : ApiTestBase
{
    [DataTestMethod]
    [DynamicRequestLocator]
    public Task Should_Create_User(string requestFileName)
    {
        return Client.AssertPostAsync<UserResponse>(
            "api/v1/users",
            requestFileName,
            requestFileName);
    }
}
```

---

**Add a JSON file. A new test appears.**

---

## What a failure looks like

The SDK provides **context-specific error outputs** that make debugging fast and intuitive. Each failure type has a
dedicated format with actionable information.

### All Failure Types at a Glance

| Icon | Failure Type                    | When It Occurs       | What It Means                                          |
|------|---------------------------------|----------------------|--------------------------------------------------------|
| 📸   | **SNAPSHOT MISMATCH**           | JSON values differ   | Business logic produces different values               |
| 📋   | **SCHEMA MISMATCH**             | Structure differs    | API contract changed (breaking change)                 |
| 🚫   | **UNEXPECTED STATUS CODE**      | Wrong HTTP status    | Status code doesn't match expectation                  |
| 📄   | **CONTENT TYPE MISMATCH**       | Wrong Content-Type   | Response is not JSON (HTML, XML, etc.)                 |
| ❌    | **ASSERT METHOD MISMATCH**      | Wrong assertion type | Using success assert with error status (or vice versa) |
| ❌    | **HTTP RESPONSE TYPE MISMATCH** | Wrong response type  | Test type doesn't match endpoint contract              |

All errors follow the same structure: Header → Failure Details → Test Info → HTTP Context → Problem Details → Suggested
Fix → Curl Command

**Note:** The `File` field in Test Information contains a clickable `file://` URI that works in most IDEs (Rider, VS
Code, Visual Studio). Click it to jump directly to the failing test line.

### Snapshot Mismatch (Value Differences)

When JSON values differ from the expected snapshot:

```plaintext
══════════════════════════════════════════════════════════════
📸 SNAPSHOT MISMATCH
══════════════════════════════════════════════════════════════

⚠️ Failure Details
──────────────────────────────────────────────────────────────

JSON values differ from the expected snapshot.
All properties exist but have different values.

📦 Test Information
──────────────────────────────────────────────────────────────

Project    : MinimalApi.Test
Class      : MinimalApi.Test.Api.Persons.PersonEndpointsTests
Method     : Should_Be_Able_To_Post_A_Person_Object
Line       : 65
File       : file:///D:/AzureDevOps/AspNetCore.Simple.MsTest.Sdk/src/MinimalApi.Test/Api/Persons/PersonEndpointsTests.cs:65

🌍 HTTP
──────────────────────────────────────────────────────────────

Method   : POST
Url      : http://localhost/api/v1/persons
Status   : 201 Created
Body     : {"id":1,"name":"Son","firstName":"Goku","age":42,"emails":[]}
Response : NewPerson.json

🔍 Differences (Count 1)
──────────────────────────────────────────────────────────────

┌────────────────────┬────────────────┬───────────────┬─────────────────┐
│ MemberPath         │ NewPerson.json │ CurrentResult │ MismatchType    │
├────────────────────┼────────────────┼───────────────┼─────────────────┤
│ content.value.name │ Son Test       │ Son           │ ValueDifference │
└────────────────────┴────────────────┴───────────────┴─────────────────┘

📄 Expected Snapshot
──────────────────────────────────────────────────────────────

{"content":{"headers":[...],"value":{"id":1,"name":"Son Test","firstName":"Goku",...}}}

📄 Current Result
──────────────────────────────────────────────────────────────

{"content":{"headers":[...],"value":{"id":1,"name":"Son","firstName":"Goku",...}}}

🔁 Reproduce Locally
──────────────────────────────────────────────────────────────

curl \
--location \
--request POST 'http://localhost/api/v1/persons' \
--header 'Content-Type: application/json' \
--data-raw '{"id":1,"name":"Son","firstName":"Goku","age":42,"emails":[]}'

══════════════════════════════════════════════════════════════
```

### Schema Mismatch (Structural Differences)

When the response structure doesn't match (missing properties, type mismatches):

```plaintext
══════════════════════════════════════════════════════════════
📋 SCHEMA MISMATCH
══════════════════════════════════════════════════════════════

⚠️ Failure Details
──────────────────────────────────────────────────────────────

Structure doesn't match expected type schema.
Properties missing, extra properties, or type mismatches detected.

📦 Test Information
──────────────────────────────────────────────────────────────

Project    : MinimalApi.Test
Class      : MinimalApi.Test.Api.Persons.PersonEndpointsTests
Method     : Should_Get_Person_By_Id
Line       : 42
File       : file:///D:/AzureDevOps/AspNetCore.Simple.MsTest.Sdk/src/MinimalApi.Test/Api/Persons/PersonEndpointsTests.cs:42

🌍 HTTP
──────────────────────────────────────────────────────────────

Method   : GET
Url      : http://localhost/api/v1/persons/1
Status   : 200 OK

🔍 Differences (Count 2)
──────────────────────────────────────────────────────────────

┌──────────────────────┬──────────────────┬───────────────┬────────────────┐
│ MemberPath           │ Expected         │ Current       │ MismatchType   │
├──────────────────────┼──────────────────┼───────────────┼────────────────┤
│ content.value.emails │ [email array]    │ null          │ MissingInFirst │
│ content.value.age    │ 42               │ null          │ MissingInFirst │
└──────────────────────┴──────────────────┴───────────────┴────────────────┘

🔁 Reproduce Locally
──────────────────────────────────────────────────────────────

curl \
--location \
--request GET 'http://localhost/api/v1/persons/1'

══════════════════════════════════════════════════════════════
```

### Assert Method Mismatch

When using success assertion (`AssertPostAsync`) with error status code:

```plaintext
══════════════════════════════════════════════════════════════
❌ ASSERT METHOD MISMATCH - SUCCESS EXPECTED
══════════════════════════════════════════════════════════════

📦 Test Information
──────────────────────────────────────────────────────────────

Project    : MinimalApi.Test
Class      : MinimalApi.Test.Api.Persons.PersonEndpointsTests
Method     : Should_Create_Person
Line       : 88
File       : file:///D:/AzureDevOps/AspNetCore.Simple.MsTest.Sdk/src/MinimalApi.Test/Api/Persons/PersonEndpointsTests.cs:88

🌍 HTTP
──────────────────────────────────────────────────────────────

Method     : POST
Url        : http://localhost/api/v1/persons
Status     : Test Type Mismatch

⚠️ Problem
──────────────────────────────────────────────────────────────

The test is declared as a SUCCESS test (AssertPostAsync, AssertGetAsync, etc.)
but the expected response has status code 500 (InternalServerError) which is an ERROR status.

📊 Details
──────────────────────────────────────────────────────────────

Test Type            : Success (expects 2xx)
Expected Status      : 500 (InternalServerError)
Status Range         : Error (4xx/5xx)

✅ Suggested Fix
──────────────────────────────────────────────────────────────

Option 1: Use error assertion method instead
  - Use AssertPostAsErrorAsync() or similar error assertion method

Option 2: Update expected response status code
  - Change the expected response to have a success status code (200, 201, etc.)

══════════════════════════════════════════════════════════════
```

### Unexpected Status Code

When the HTTP status code doesn't match expectations:

```plaintext
══════════════════════════════════════════════════════════════
🚫 UNEXPECTED STATUS CODE
══════════════════════════════════════════════════════════════

⚠️ Failure Details
──────────────────────────────────────────────────────────────

Expected   : 200 (Success)
Actual     : 400 (Bad Request)

📦 Test Information
──────────────────────────────────────────────────────────────

Project    : MinimalApi.Test
Class      : MinimalApi.Test.Api.Persons.PersonEndpointsTests
Method     : Should_Create_Person
Line       : 65
File       : file:///D:/AzureDevOps/AspNetCore.Simple.MsTest.Sdk/src/MinimalApi.Test/Api/Persons/PersonEndpointsTests.cs:65

🌍 HTTP
──────────────────────────────────────────────────────────────

Method   : POST
Url      : http://localhost/api/v1/persons
Status   : 400 Bad Request

🔁 Reproduce Locally
──────────────────────────────────────────────────────────────

curl \
--location \
--request POST 'http://localhost/api/v1/persons' \
--header 'Content-Type: application/json' \
--data-raw '{"name":"Invalid"}'

══════════════════════════════════════════════════════════════
```

### Why This Matters

You immediately see:

1. **Failure type**: Snapshot mismatch vs Schema mismatch vs Assert method issue
2. **Exact location**: `content.value.name` with deep path precision
3. **Expected vs actual**: Side-by-side comparison
4. **HTTP context**: Method, URL, status code, request body
5. **Reproduction command**: Ready-to-run `curl`
6. **Suggested fixes**: Actionable guidance

That is a completely different debugging experience from:

```csharp
Assert.AreEqual("Son", response.Name);  // ❌ No context, no curl, no path
```

This SDK does not just tell you that something failed. It tells you **what kind of failure**, **where**, **what changed
**, **under which HTTP call**, and **how to replay it now**.

### Response Type Mismatch

When test's response type doesn't match endpoint contract:

```plaintext
══════════════════════════════════════════════════════════════
❌ HTTP RESPONSE TYPE MISMATCH
══════════════════════════════════════════════════════════════

📦 Test Information
──────────────────────────────────────────────────────────────

Project    : MinimalApi.Test
Class      : MinimalApi.Test.Api.Persons.PersonEndpointsTests
Method     : Should_Create_Person
Line       : 65
File       : file:///D:/AzureDevOps/AspNetCore.Simple.MsTest.Sdk/src/MinimalApi.Test/Api/Persons/PersonEndpointsTests.cs:65

🌍 HTTP
──────────────────────────────────────────────────────────────

Method     : POST
Url        : http://localhost/api/v1/persons
Status     : Type Mismatch
Source     : MinimalApi.Api.Persons.V1.CreatePersonEndpoint

🔍 Type Validation
──────────────────────────────────────────────────────────────

┌─────────────┬────────────────────────┬────────────────────┬───────┐
│ Status Code │ Endpoint Response Type │ Declared Test Type │ Match │
├─────────────┼────────────────────────┼────────────────────┼───────┤
│ 201         │ Person                 │ UnknownResponse    │ ✗     │
└─────────────┴────────────────────────┴────────────────────┴───────┘

The test is a success (2xx) test and declares response type 'UnknownResponse',
but none of the endpoint's success (2xx) status codes return this type.

Endpoint defines: 201 → Person

📝 Assert Call
──────────────────────────────────────────────────────────────

return Client.AssertPostAsync<UnknownResponse>("api/v1/persons",
                                               new Person(1, "Son", "Goku",
                                                          42, ImmutableList<Email>.Empty),
                                               "NewPerson.json");

✅ Suggested Fix
──────────────────────────────────────────────────────────────

return Client.AssertPostAsync<Person>("api/v1/persons",
                                      new Person(1, "Son", "Goku",
                                                 42, ImmutableList<Email>.Empty),
                                      "NewPerson.json");

🔁 Reproduce Locally
──────────────────────────────────────────────────────────────

curl \
--location \
--request POST 'http://localhost/api/v1/persons' \
--header 'Content-Type: application/json' \
--data-raw '{"id":1,"name":"Son","firstName":"Goku","age":42,"emails":[]}'

══════════════════════════════════════════════════════════════
```

### Smart endpoint validation with fallback

The SDK validates that your test's response type matches the endpoint's contract using a three-tier strategy.

**Tier 1: `[ProducesResponseType]` attributes**

When your endpoint declares explicit response types:

```csharp
[HttpPost("errors/not-implemented")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public void ThrowNotImplementedException() { ... }
```

The SDK validates your test type against the declared status codes. Success tests (`AssertPostAsync`) are checked
against 2xx responses. Error tests (`AssertPostAsErrorAsync`) are checked against 4xx/5xx responses.

**Tier 2: Expected response JSON fallback**

If no `[ProducesResponseType]` attributes exist, the SDK extracts the status code from your **expected response snapshot
**:

```json
{
  "StatusCode": "InternalServerError",
  "IsSuccessStatusCode": false,
  "Content": {
    "Value": {
      "title": "Implementation is missing",
      "status": 500
    }
  }
}
```

This enables validation even when developers forget to add attributes. The SDK parses both numeric (`500`) and enum
string (`"InternalServerError"`) formats.

**Tier 3: Assert method validation**

The SDK catches when the assertion method doesn't align with the expected status code. This uses the same standardized
error format as other failures:

```plaintext
══════════════════════════════════════════════════════════════
❌ ASSERT METHOD MISMATCH - SUCCESS EXPECTED
══════════════════════════════════════════════════════════════

📦 Test Information
──────────────────────────────────────────────────────────────

Project    : MinimalApi.Test
Class      : MinimalApi.Test.Api.Persons.PersonEndpointsTests
Method     : Should_Create_Person
Line       : 88
File       : file:///D:/AzureDevOps/AspNetCore.Simple.MsTest.Sdk/src/MinimalApi.Test/Api/Persons/PersonEndpointsTests.cs:88

🌍 HTTP
──────────────────────────────────────────────────────────────

Method     : POST
Url        : http://localhost/api/v1/persons
Status     : Test Type Mismatch

⚠️ Problem
──────────────────────────────────────────────────────────────

The test is declared as a SUCCESS test (AssertPostAsync, AssertGetAsync, etc.)
but the expected response has status code 500 (InternalServerError) which is an ERROR status.

📊 Details
──────────────────────────────────────────────────────────────

Test Type            : Success (expects 2xx)
Expected Status      : 500 (InternalServerError)
Status Range         : Error (4xx/5xx)

✅ Suggested Fix
──────────────────────────────────────────────────────────────

Option 1: Use error assertion method instead
  - Use AssertPostAsErrorAsync() or similar error assertion method

Option 2: Update expected response status code
  - Change the expected response to have a success status code (200, 201, etc.)

══════════════════════════════════════════════════════════════
```

This catches common mistakes like using `AssertPostAsync` when you meant `AssertPostAsErrorAsync`, or vice versa. The
header clearly shows whether the test expected SUCCESS or ERROR.

**Why this matters:**

- catches `ProblemDetails` vs `ValidationProblemDetails` confusion
- works even without explicit attributes
- prevents wrong test type usage
- uses test data that already exists

---

### API versioning - V1 and V2 side by side

Endpoint validation knows which api version every endpoint is mapped to, so the same route can exist in V1 and V2
with different response types:

```csharp
group.MapGet("number", () => Results.Ok(1)).Produces<int>().MapToApiVersion(1);
group.MapGet("number", () => Results.Ok("one")).Produces<string>().MapToApiVersion(2);
```

```csharp
await Client.AssertGetAsync<int>("api/v1/versioning/number", expectedResult: "1");

await Client.AssertGet("api/versioning/number")
            .WithHeader("x-api-version", "2")   // or .WithQueryParameter("api-version", 2)
            .Produces<string>(HttpStatusCode.OK)
            .ExpectedResponse("one")
            .ExecuteAsync();
```

The requested version is read where your api reads it. The sdk asks the api's own `ApiVersionReader` (Asp.Versioning
or `Microsoft.AspNetCore.Mvc.Versioning`): url segment (`/v2/`), query string, header, media type
(`Accept: application/json;v=2`) or any combination - custom names included, no setting needed. Only when the reader
cannot be detected, override it with the same reader type the api uses:

```csharp
services.AddAssertableHttpClient(configuration, settings =>
    settings.ApiVersionReader = new HeaderApiVersionReader("x-my-version"));
```

> Controllers on `Microsoft.AspNetCore.Mvc.Versioning` need `[ApiController]` - that package versions api
> controllers only, otherwise `[MapToApiVersion]` is ignored by routing.

---

### Endpoint-only validation mode

Sometimes you need to validate that an endpoint exists and returns the correct type, but don't care about the response
content. Perfect for process chain tests or when the endpoint is already thoroughly tested elsewhere.

**Simple syntax - no response comparison:**

```csharp
// Validates endpoint exists and returns GetAllNodesResponse
// Skips response content comparison automatically
await Client.AssertGetAsync<GetAllNodesResponse>("api/v1/nodes");
```

**With explicit control:**

```csharp
// Same as above, but explicit
await Client.AssertGetAsync<GetAllNodesResponse>("api/v1/nodes", 
                                                  ignoreResponse: true);

// Full response comparison (default when expectedResult provided)
await Client.AssertGetAsync<GetAllNodesResponse>("api/v1/nodes", 
                                                  "ExpectedNodes.json");
```

**What gets validated:**

- ✅ Endpoint exists and is reachable
- ✅ Response type matches endpoint contract
- ✅ HTTP status code is success (2xx)
- ✅ Request executes without errors
- ⏭️ Response content comparison skipped

**Why this matters:**

In large systems with lots of backend services, you often have:

- **Deep tests** that validate full response snapshots (detailed unit/integration tests)
- **Process tests** that validate multi-step workflows where intermediate calls just need to succeed

This feature lets you write process tests that stay fast and focused:

```csharp
[TestMethod]
public async Task Complete_User_Registration_Flow()
{
    // Step 1: Create user (validate full response)
    var user = await Client.AssertPostAsync<CreateUserResponse>(
        "api/v1/users", 
        "NewUser.json", 
        "NewUser.json");
    
    // Step 2: Send verification email (just validate it succeeds)
    await Client.AssertPostAsync<EmailSentResponse>(
        $"api/v1/users/{user.Id}/send-verification");
    
    // Step 3: Verify email (just validate it succeeds)  
    await Client.AssertPostAsync<VerificationResponse>(
        $"api/v1/users/{user.Id}/verify");
    
    // Step 4: Get final user state (validate full response)
    await Client.AssertGetAsync<GetUserResponse>(
        $"api/v1/users/{user.Id}",
        "VerifiedUser.json");
}
```

---

### Response as C# Objects

Instead of JSON strings, you can use C# objects for both request and response. This gives you compile-time type safety,
better IDE support, and eliminates string-based JSON files for simple test cases.

**Traditional JSON-based approach:**

```csharp
[TestMethod]
public Task Should_Create_Person()
{
    return Client.AssertPostAsync<Person>(
        "api/v1/persons",
        "CreatePerson.json",       // Request JSON file
        "ExpectedPerson.json");    // Expected response JSON file
}
```

**New object-based approach:**

```csharp
[TestMethod]
public Task Should_Create_Person()
{
    var personToCreate = new Person(
        Id: 0,
        Name: "Son",
        FirstName: "Goku",
        Age: 99,
        Emails: ImmutableList<Email>.Empty);

    var expectedPerson = new Person(
        Id: 1,
        Name: "Son",
        FirstName: "Goku",
        Age: 99,
        Emails: ImmutableList<Email>.Empty);

    return Client.AssertPostAsync("api/v1/persons", 
                                  personToCreate, 
                                  expectedPerson);
}
```

**Benefits:**

- ✅ **Type safety**: Compiler catches errors before runtime
- ✅ **Refactoring support**: Rename properties with IDE refactoring tools
- ✅ **IntelliSense**: Full autocomplete for object properties
- ✅ **Less boilerplate**: No need to create JSON files for simple cases
- ✅ **Same validation**: Full HTTP response snapshots, structured diffs, curl generation
- ✅ **Flexible**: Mix and match with JSON files as needed

**Supported methods:**

All assert methods support object-based responses:

```csharp
// GET with object response
await Client.AssertGetAsync("api/v1/persons/1", expectedPerson);

// POST with object request and response
await Client.AssertPostAsync("api/v1/persons", requestPerson, expectedPerson);

// PUT with object request and response
await Client.AssertPutAsync("api/v1/persons", requestPerson, expectedPerson);

// PATCH with object request and response
await Client.AssertPatchAsync("api/v1/persons", requestPerson, expectedPerson);

// QUERY with object request and response
await Client.AssertQueryAsync("api/v1/persons/search", searchRequest, expectedResults);

// DELETE with object response
await Client.AssertDeleteAsync<DeleteConfirmation>("api/v1/persons/1", expectedConfirmation);
```

**Error scenarios with objects:**

```csharp
[TestMethod]
public Task Should_Return_NotFound_Error()
{
    var expectedError = new
    {
        Title = "Person not found",
        Status = 404,
        Detail = "The person with the Id: 999 does not exist",
        Id = 999
    };

    return Client.AssertGetAsErrorAsync("api/v1/persons/999",
                                        expectedError,
                                        skipEndpointValidation: true,
                                        expectedHttpStatusCode: HttpStatusCode.NotFound);
}
```

**Ignoring dynamic fields:**

Use `differenceFunc` to ignore generated IDs or timestamps:

```csharp
[TestMethod]
public Task Should_Create_Person_Ignore_Id()
{
    var personToCreate = TestHelpers.CreateValidPerson();

    var expectedPerson = new Person(
        Id: 0,  // Will be ignored
        Name: personToCreate.Name,
        FirstName: personToCreate.FirstName,
        Age: personToCreate.Age,
        Emails: personToCreate.Emails);

    return Client.AssertPostAsync("api/v1/persons",
                                  personToCreate,
                                  expectedPerson,
                                  differenceFunc: diffs => 
                                      diffs.Where(d => !d.MemberPath.Contains("id")));
}
```

Or use the `differenceFilter` predicate shorthand — same result, no manual `Where`:

```csharp
return Client.AssertPostAsync("api/v1/persons",
                              personToCreate,
                              expectedPerson,
                              differenceFilter: d => !d.MemberPath.Contains("id"));
```

See [Predicate shorthand: `differenceFilter`](#predicate-shorthand-differencefilter) for details.

**When to use objects vs JSON files:**

| Scenario                      | Use                                          |
|-------------------------------|----------------------------------------------|
| Simple, stable test data      | **C# objects** - Type-safe, less overhead    |
| Complex nested structures     | **JSON files** - Easier to read and maintain |
| Dynamic test data generation  | **C# objects** - Programmatic control        |
| Snapshot-driven workflows     | **JSON files** - File-based test discovery   |
| Shared test data across tests | **JSON files** - Reusable snapshots          |
| Type-checked domain models    | **C# objects** - Compile-time safety         |

**Mixing approaches:**

You can mix objects and JSON files based on your needs:

```csharp
// Request as object, expected response from JSON file
await Client.AssertPostAsync<Person>(
    "api/v1/persons",
    personToCreate,
    "ExpectedPerson.json");

// Request from JSON file, expected response as object
await Client.AssertPostAsync(
    "api/v1/persons",
    "CreatePerson.json",
    expectedPerson);
```

The SDK automatically serializes objects to JSON and performs the same deep comparison, structured diff, and HTTP
context output as with JSON files.

---

### Skip endpoint validation

Sometimes you need to test external APIs or use different response types than what the endpoint declares. In these
cases, endpoint validation becomes a blocker rather than a helper.

**When to skip endpoint validation:**

- Testing external APIs where endpoint metadata is not available
- Using a different response type than defined in the endpoint contract
- Working with OpenAPI specs not yet integrated into your codebase
- Testing legacy endpoints without proper `[ProducesResponseType]` attributes

**How to use it:**

```csharp
// Test external API without endpoint validation
await Client.AssertGetAsync<ExternalApiResponse>(
    "https://external-api.com/v1/data",
    "ExpectedResponse.json",
    skipEndpointValidation: true);

// Use custom response type for endpoint
await Client.AssertPostAsync<CustomResponse>(
    "api/v1/users",
    "Request.json",
    "Response.json",
    skipEndpointValidation: true);
```

**What gets validated when skipped:**

- ✅ HTTP status code matches expectation (success vs error)
- ✅ Response content comparison (if `expectedResult` provided)
- ✅ Request executes successfully
- ⏭️ Endpoint metadata validation skipped
- ⏭️ Response type contract checking skipped

**What gets skipped:**

- Type checking against `[ProducesResponseType]` attributes
- Endpoint existence validation
- Status code to response type mapping

**Difference from `ignoreResponse`:**

| Feature                                  | `ignoreResponse: true`                | `skipEndpointValidation: true`         |
|------------------------------------------|---------------------------------------|----------------------------------------|
| Validates endpoint exists                | ✅ Yes                                 | ❌ No                                   |
| Validates response type matches endpoint | ✅ Yes                                 | ❌ No                                   |
| Compares response content                | ❌ No                                  | ✅ Yes (if expectedResult provided)     |
| Use case                                 | Process tests where call must succeed | External APIs or custom response types |

**Example: Testing external API**

```csharp
[TestMethod]
public async Task Should_Fetch_GitHub_User()
{
    // GitHub API is external - no endpoint metadata available
    await Client.AssertGetAsync<GitHubUser>(
        "https://api.github.com/users/octocat",
        "GitHubUser.json",
        skipEndpointValidation: true);
}
```

**Example: Custom response transformation**

```csharp
[TestMethod]
public async Task Should_Transform_Response()
{
    // Endpoint returns User, but we transform to UserViewModel in test
    await Client.AssertGetAsync<UserViewModel>(
        "api/v1/users/123",
        "UserViewModel.json",
        skipEndpointValidation: true);
}
```

**Future enhancement:**

Later versions may support OpenAPI spec integration for external APIs, allowing endpoint validation even for external
services. This would involve downloading and parsing OpenAPI specs at runtime - a bigger round trip that's not currently
implemented.

---

## Why this saves ridiculous amounts of time

### Traditional API testing

Typical API tests tend to look like this:

```csharp
Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
Assert.AreEqual("application/json; charset=utf-8", response.Content.Headers.ContentType?.ToString());
Assert.AreEqual("Son", body.Name);
Assert.AreEqual("Goku", body.FirstName);
Assert.AreEqual(99, body.Age);
// ...and so on
```

That approach costs time in three places:

- writing the assertions
- maintaining them when the contract changes
- figuring out what actually broke

### With this SDK

```csharp
await Client.AssertPostAsync<UserResponse>(
    "api/v1/users",
    "CreateUser.json",
    "CreateUser.json");
```

You get:

- full-response verification instead of cherry-picked assertions
- automatic regression detection when new fields appear
- structured diff output instead of vague failures
- replayable `curl` output instead of manual reproduction steps

### Boilerplate reduction that actually matters

| Task                                           | Traditional approach                         | This SDK                    |
|------------------------------------------------|----------------------------------------------|-----------------------------|
| Add a new edge case                            | Add `DataRow` + add JSON + keep them in sync | Add one JSON file           |
| Validate headers + body + status               | Multiple asserts                             | One snapshot                |
| Reproduce a failed request                     | Rebuild it manually                          | Paste generated `curl`      |
| See nested mismatch location                   | Manually inspect payloads                    | Read `MemberPath`           |
| Update snapshots after intentional API changes | Rewrite asserts                              | Enable snapshot update mode |

### The real multiplier: JSON-driven scaling

With `DynamicRequestLocator`, test count scales with files, not attributes.

- 3 scenarios? Add 3 files
- 30 edge cases? Add 30 files
- new bug found in production? Add one JSON file and you have a permanent regression test

That is why this feels like a productivity tool, not just a test library.

---

## Unique features

### `DynamicRequestLocator`: add a JSON file, get a test

This is the killer idea.

```csharp
[DataTestMethod]
[DynamicRequestLocator]
public Task Should_Create_User(string requestFileName)
{
    return Client.AssertPostAsync<UserResponse>(
        "api/v1/users",
        requestFileName,
        requestFileName);
}
```

If the `Requests` folder contains:

- `ValidUser.json`
- `AdminUser.json`
- `MissingField.json`

then the test runner gets one case per file automatically.

No manual `[DataRow]`. No sync issues. No silent gaps.

**Why it matters:**

- adding a case is just adding a file
- deleting a case is just deleting a file
- file names become readable test names
- coverage naturally stays aligned with your snapshot set

If you have many input variations, this feature alone changes the economics of testing.

---

### Full HTTP response snapshots

This SDK validates the full HTTP response, not just the JSON body.

A single snapshot can include:

- response body
- status code
- headers
- trailing headers
- success state

```json
{
  "Content": {
    "Headers": [
      {
        "Key": "Content-Type",
        "Value": [ "application/json; charset=utf-8" ]
      }
    ],
    "Value": {
      "Id": 1,
      "Name": "Son"
    }
  },
  "StatusCode": "OK",
  "Headers": [],
  "TrailingHeaders": [],
  "IsSuccessStatusCode": true
}
```

That means changes in headers, status, or response shape are caught by the same test.

---

### Structured diffs with deep `MemberPath` precision

When a snapshot fails, you do not get a vague object mismatch. You get exact paths.

```plaintext
 ---------------------------------------------------------------------------------- 
 | MemberPath         | SonGokuNewResponse.json | CurrentResult | MismatchType    |
 ---------------------------------------------------------------------------------- 
 | content.value.name | Son 1                   | Son           | ValueDifference |
 ----------------------------------------------------------------------------------
```

This is especially valuable when:

- payloads are nested
- arrays are involved
- a response changed in only one deep property
- you need to distinguish missing vs changed values

Supported mismatch types include:

- `ValueDifference`
- `MissingInFirst`
- `MissingInSecond`

### Array length mismatches

When array lengths differ, the SDK consolidates element-level differences into a single array-level entry.

Instead of showing:

```plaintext
| content.value.emails[0] | null | {"emailAddress": "test@example.com"} | MissingInFirst |
| content.value.emails[1] | null | {"emailAddress": "user@example.com"} | MissingInFirst |
```

You get:

```plaintext
DIFFERENCES
 ----------------------------------------------------------------------------------- 
 | MemberPath           | NewPersonParameter.json | CurrentResult | MismatchType   |
 ----------------------------------------------------------------------------------- 
 | content.value.emails | [] (0 items)            | [2 item(s)]   | MissingInFirst |
 -----------------------------------------------------------------------------------
```

This makes it immediately clear that the issue is array length, not individual element values.

When arrays have mixed differences (some elements changed, some missing), the SDK shows element-level details.
Consolidation only happens when all elements are uniformly missing or added.

---

### Built-in `curl` generation

Every failed test includes a ready-to-run `curl` command.

```sh
curl \
--request POST 'https://localhost:5001/api/v1/users' \
--header 'Content-Type: application/json' \
--data-raw '{ ... }'
```

That means:

- faster debugging
- easier collaboration
- simpler reproduction outside the test runner
- better handoff between test failures and API investigation

The generated `curl` output alone removes a surprising amount of wasted time.

---

### Automatic test generation from live traffic

You can generate tests from actual API usage.

```csharp
app.UseTestCreator();
```

The middleware captures requests and responses and turns them into test assets.

This is useful for:

- bootstrapping regression coverage quickly
- documenting legacy APIs
- converting exploratory testing into permanent test cases
- generating real examples from live behavior

---

### Enum test cases without `DataRow` boilerplate

If you need one test per enum value, use `EnumTestCase`.

```csharp
[DataTestMethod]
[EnumTestCase<Status>()]
public async Task Should_Handle_Status(Status status)
{
    // test logic
}
```

Instead of manually listing enum values with `[DataRow]`, test cases are generated automatically.

This is small, but on large suites it removes a lot of repetitive noise.

---

### Snapshot auto-update mode

When an API change is intentional, updating snapshots should be easy.

You can enable snapshot writing per test:

```csharp
await Client.AssertPostAsync<CreateUserResponse>(
    "api/v1/users",
    "CreateUser.json",
    "CreateUser.json",
    writeResponse: true);
```

Or globally (see [Configuration via TestSdkSettings](#configuration-via-testsdksettings)):

```csharp
services.AddAssertableHttpClient(configuration, settings => settings.WriteResponse = true);
```

Or via environment variable:

```plaintext
TestSdkSettings__WriteResponse=true
```

Use it when:

- refactoring response contracts
- updating baselines after intentional changes
- regenerating snapshots across a suite

---

### Global and scoped ignore strategies

Some values are dynamic and should not break the test: timestamps, GUIDs, trace IDs, database-generated IDs.

Global ignore example:

```csharp
services.AddAssertableHttpClient(configuration, settings =>
    settings.DifferenceFunc = differences => differences.Where(difference => !difference.MemberPath.Contains("timestamp")));
```

Scoped ignore example:

```csharp
await Client.AssertPostAsync<AddUserReponse>(
    "api/v1/users",
    "NewUser.json",
    "NewUser.json",
    differenceFunc: differences =>
    {
        foreach (var difference in differences)
        {
            if (difference.MemberPath == "content.value.id")
            {
                continue;
            }

            yield return difference;
        }
    });
```

This lets you keep snapshots strict where they should be strict and flexible where they must be flexible.

#### Predicate shorthand: `differenceFilter`

The `DifferenceFunc` examples above require you to iterate the differences yourself. If you only want to
decide per difference whether to keep it, use the `differenceFilter` predicate instead — the SDK does the
iteration for you. **Return `true` to keep a difference, `false` to ignore it** (same semantics as LINQ `Where`).

Global:

```csharp
// Keep every difference except database-generated ids.
services.AddAssertableHttpClient(configuration, settings =>
    settings.DifferenceFilter = difference => difference.MemberPath != "content.value.id");
```

Scoped (per assert):

```csharp
await Client.AssertPostAsync<AddUserReponse>(
    "api/v1/users",
    "NewUser.json",
    "NewUser.json",
    differenceFilter: difference => !difference.MemberPath.Contains("timestamp"));
```

`differenceFilter` runs in addition to `DifferenceFunc`: a difference is reported only when the global
`DifferenceFunc`, the per-assert `differenceFunc`, and both (global + scoped) `differenceFilter` predicates
all keep it. You can mix and match — use `DifferenceFunc` when you need full control over the sequence, and
`differenceFilter` when a simple per-item condition is enough.

Order of evaluation: global `DifferenceFunc` → per-assert `differenceFunc` → global `DifferenceFilter`
**and** per-assert `differenceFilter`.

> **`MemberPath` format:** it is the camelCase JSON path exactly as printed in the differences table,
> e.g. `content.value.id` or `content.value.emails[1].type` - not the C# property name. Compare exact
> paths with `==`, or use `Contains(..., StringComparison.OrdinalIgnoreCase)` for a looser match.

#### Order-independent arrays

Some arrays carry no meaningful order (tags, an OpenAPI `anyOf`, anything a producer emits in a different
order per run). Mark them globally with `OrderIndependentArrayFilter` - their elements are then *matched*
instead of compared index by index, so a pure reordering is no difference, while a missing or changed element
still is:

```csharp
services.AddAssertableHttpClient(configuration, settings =>
    settings.OrderIndependentArrayFilter = array => array.Path == "content.value.tags");
```

`JsonArrayContext.Path` is index-free; `JsonArrayContext.PropertyName` (e.g. `array => array.PropertyName is "anyOf"`)
matches every array with that name. For object comparisons of your own types, prefer the type-safe per-assert
`orderFunc` of `Assert.That.ObjectsAreEqual` - it also normalizes what gets written into the snapshot.

---

### Dynamic parameter replacement

If your snapshot needs a runtime value, use placeholders.

```csharp
var user = await CreateUserAsync();

await Client.AssertGetAsync<GetUserByIdResponse>(
    $"api/v1/users/{user.Id}",
    "GetUser.json",
    [
        ("$Id$", user.Id)
    ]);
```

Snapshot:

```json
{
  "content": {
    "value": {
      "id": "$Id$",
      "name": "Son",
      "age": 99
    }
  }
}
```

This keeps snapshots deterministic while still supporting dynamic test flows.

---

### Retry support for unstable scenarios

For eventual consistency or flaky integration points, use `SnapshotTestMethod`.

```csharp
[SnapshotTestMethod(maxRetries: 3)]
public async Task Should_Eventually_Be_Consistent()
{
    await Client.AssertGetAsync<Response>("api/eventual", "Response.json");
}
```

Useful for:

- eventual consistency
- async propagation delays
- snapshot creation flows that need retries before settling

---

## More examples / advanced usage

### Standard API snapshot test

```csharp
[TestClass]
public class Persons : ApiTestBase
{
    [TestMethod]
    public Task Should_Be_Able_To_Post_A_Person_By_Json()
    {
        return Client.AssertPostAsync<Person>(
            "api/tests/v1/persons",
            "SonGoku.json",
            "SonGoku.json");
    }
}
```

### Raw JSON input

Possible, but better for small payloads only.

```csharp
[TestMethod]
public Task Should_Return_No_Users_If_No_One_Was_Added()
{
    return Client.AssertGetAsync<GetAllUsersResponse>(
        "v1/users",
        """{ "Users": [] }""");
}
```

### Ignore generated IDs

Register it once for the whole test project with
`services.AddAssertableHttpClient(configuration, settings => settings.DifferenceFunc = IgnoreId);`,
or pass it per assert as `differenceFunc: IgnoreId`.

```csharp
private static IEnumerable<Difference> IgnoreId(ImmutableList<Difference> differences)
{
    foreach (var difference in differences)
    {
        if (difference.MemberPath == "content.value.id")
        {
            continue;
        }

        yield return difference;
    }
}
```

### Simple object comparison

This is available too, but the primary value of the SDK is the ASP.NET Core API testing workflow.

```csharp
[TestMethod]
public void Simple_Object_Comparison()
{
    var person1 = new Person("Son", "Goku", 29);
    var person2 = new Person("Muten", "Roshi", 63);

    Assert.That.ObjectsAreEqual(person1, person2, title: "Persons are not equal");
}
```

Example output:

```plaintext
Persons are not equal

 ----------------------------------
 | MemberPath | person1 | person2 |
 ----------------------------------
 | Name       | Son     | Muten   |
 ----------------------------------
 | FamilyName | Goku    | Roshi   |
 ----------------------------------
 | Age        | 29      | 63      |
 ----------------------------------
```

### Custom comparison strategies

The SDK uses a **Strategy Pattern** for comparisons, making it extensible for custom types.

**Built-in strategies:**

1. **`StringComparisonStrategy`** - Line-by-line comparison (like git diff) for string types
    - Perfect for comparing console outputs, log files, error messages
    - Use `.txt` files as snapshots for string comparisons
2. **`JsonComparisonStrategy`** - Deep object comparison via JSON serialization (fallback for all non-string types)
    - Use `.json` files as snapshots for object comparisons

**How it works:**

- Strategies are checked in registration order via `CanCompare()`
- First matching strategy handles the comparison
- String comparisons use line-by-line diff
- All other types use JSON deep comparison

**Example: String comparison from file**

```csharp
[TestMethod]
public void Compare_Error_Message()
{
    var error = GetErrorMessage();
    
    // Uses StringComparisonStrategy for line-by-line comparison
    Assert.That.ObjectsAreEqual<string>(
        expectedObjectAsJson: "ExpectedError.txt", 
        currentObject: error.Message);
}
```

**Example: Custom CSV comparison strategy**

```csharp
public class CsvComparisonStrategy : ComparisonStrategyBase<CsvData>
{
    protected override ComparisonResult CompareTyped(ObjectAssertContext<CsvData> context)
    {
        var expected = ParseCsv(context.ResolvedExpectedJson);
        var current = context.Current;
        
        var differences = CompareCsvRows(expected, current);
        
        return new ComparisonResult
        {
            Differences = differences,
            FormattedExpected = FormatCsv(expected),
            FormattedCurrent = FormatCsv(current),
            HasSchemaMismatch = differences.Any(d => d.MismatchType != MismatchType.ValueDifference)
        };
    }
}
```

**Registration:**

```csharp
// In your test setup (before running tests)
services.AddSingleton<ISpecificComparisonStrategy, CsvComparisonStrategy>();
services.AddComparisonStrategy(); // Adds built-in strategies (String + JSON)
```

---

## Configuration via TestSdkSettings

Every global setting of the SDK lives in one class, `TestSdkSettings`, configured once per test project.
There are no static settings properties. Precedence, lowest first:

1. **Defaults**
2. **appsettings.json / environment variables** - section `TestSdkSettings` (useful for CI/CD)
3. **Code** - an `Action<TestSdkSettings>` for everything that cannot come from configuration

Per-test deviations go through the per-assert parameters (`differenceFilter:`, `differenceFunc:`,
`skipEndpointValidation:`, `writeResponse:`, ...) - never by changing global settings inside a test.

### Available Settings

| Setting                   | Type           | Default         | Description                                               |
|---------------------------|----------------|-----------------|-----------------------------------------------------------|
| `OutputMode`              | `OutputMode`   | `Human`         | Output format: Human, Ai, or Hybrid                       |
| `OutputRendering`         | `OutputRendering` | `Auto`       | Output look: Auto, Graphics, or PlainText                 |
| `TestMethodAttribute`     | `string`       | `[TestMethod]`  | Test method attribute for code generation                 |
| `ResponseFolderName`      | `string`       | `Responses`     | Folder name for response snapshots                        |
| `RequestFolderName`       | `string`       | `Requests`      | Folder name for request payloads                          |
| `VolatileHeaderNames`     | `string[]`     | See defaults    | HTTP headers to ignore in snapshot comparison             |
| `LegacyResponseFolderNames` | `string[]`   | Various         | Legacy folder names for backward compatibility            |
| `LegacyRequestFolderName` | `string[]`     | Various         | Legacy request folder names for backward compatibility    |
| `WriteResponse`           | `bool`         | `false`         | Record every snapshot (Debug builds only)                 |
| `SkipEndpointValidation`  | `bool`         | `false`         | Skip the endpoint validation for every assert             |
| `ShowTokenInCurl`         | `bool`         | `false`         | Print the bearer token in curl output instead of masking  |
| `JsonSerializerOptions`   | `JsonSerializerOptions` | camelCase, enums as strings | The api's json options - code only |
| `DifferenceFunc`          | `Func<...>`    | keep all        | Global list transform over the differences - code only    |
| `DifferenceFilter`        | `Predicate<Difference>` | keep all | Global per-difference predicate - code only              |
| `OrderIndependentArrayFilter` | `Predicate<JsonArrayContext>?` | `null` | Arrays compared as sets - code only          |
| `LogAction`               | `Action<string>` | `Console.WriteLine` | Where curl commands and diagnostics go - code only    |

### Configuration Examples

**Via Environment Variable:**
```bash
TestSdkSettings__OutputMode=Ai
TestSdkSettings__WriteResponse=true
TestSdkSettings__ResponseFolderName=ExpectedResponses
```

**Via appsettings.json:**
```json
{
  "TestSdkSettings": {
    "OutputMode": "Ai",
    "ResponseFolderName": "ExpectedResponses",
    "RequestFolderName": "Payloads",
    "VolatileHeaderNames": [
      "traceparent",
      "X-Correlation-Id",
      "X-My-Custom-Header"
    ]
  }
}
```

**Note:** When overriding array properties like `VolatileHeaderNames`, you **replace** the defaults entirely. 
List every header name you want to ignore - the defaults are not merged.

**Via code** - always the same call. With `ApiTestBase<TStartup>` you make it in the `registerServices`
callback; the base class registers the SDK once more afterwards and keeps your settings:

```csharp
_apiTestBase = new ApiTestBase<Program>("Development",
                                        (services, configuration) =>
                                        {
                                            services.AddAssertableHttpClient(configuration, settings =>
                                            {
                                                settings.JsonSerializerOptions = MyApiJsonOptions.Create();
                                                settings.DifferenceFilter = difference => difference.MemberPath != "content.value.id";
                                            });
                                        });
```

**With your own host** - the very same call:

```csharp
services.AddAssertableHttpClient(configuration, settings => settings.ShowTokenInCurl = true);
```

**Without any host** (pure `Assert.That.ObjectsAreEqual` tests) the SDK runs on its own container, configured
from the environment - e.g. `TestSdkSettings__OutputMode=Ai`. The code-only settings (`DifferenceFunc`,
`JsonSerializerOptions`, ...) need a host registered via `AddAssertableHttpClient`.

**Replacing the assertable client:** register your own `IAssertableHttpClient` before
`AddAssertableHttpClient` - the SDK keeps an existing registration.

**Explaining your own failures:** derive from `TestErrorHandler<TException>` and register it as
`ITestErrorHandler` - before or after `AddAssertableHttpClient`. It is asked before the SDK's catch-all;
return an empty string to pass the exception on to the next handler.

```csharp
public sealed class DomainRuleErrorHandler : TestErrorHandler<DomainRuleViolatedException>
{
    protected override Task<string> HandleExceptionAsync(IObjectAssertContext context, DomainRuleViolatedException exception)
        => Task.FromResult($"DOMAIN RULE VIOLATED: {exception.Message}");
}

services.AddSingleton<ITestErrorHandler, DomainRuleErrorHandler>();
```

### Type-Safe Configuration

`TestSdkSettings` is a plain settings record - data only, no logic - providing:
- ✅ **Type safety** - Enums like `OutputMode` instead of strings
- ✅ **One source** - one instance per test project, injected wherever the SDK needs it
- ✅ **IntelliSense** - Full IDE support in configuration files
- ✅ **Automatic binding** - ASP.NET Core configuration system handles the rest

### Upgrading from 10.x (breaking changes)

`services.AddAssertableHttpClient(configuration, settings => ...)` is the only public registration now:

| Removed from the public API                                                    | Replacement                                                                  |
|--------------------------------------------------------------------------------|------------------------------------------------------------------------------|
| `HttpClientAssertExtensions.Setup(provider)`                                   | nothing - the started host's provider is handed over automatically           |
| `HttpClientAssertExtensions.Setup(settings => ...)`                            | `AddAssertableHttpClient(configuration, settings => ...)`                    |
| `services.AddTestSdkSettings(...)`                                             | `AddAssertableHttpClient(configuration, settings => ...)`                    |
| `AddAssertableHttpClientFactory()` and the other `services.Add…()` building blocks | internal - `AddAssertableHttpClient` registers everything                |

### Upgrading from 9.5.x (breaking changes)

The static settings properties are gone - every global setting now lives on `TestSdkSettings`:

| Removed                                                                                      | Replacement                                                               |
|----------------------------------------------------------------------------------------------|---------------------------------------------------------------------------|
| `HttpClientAssertExtensions.JsonSerializerOptions` / `AssertObjectExtensions.JsonSerializerOptions` | `settings.JsonSerializerOptions`                                     |
| `HttpClientAssertExtensions.SkipEndpointValidation`                                          | `settings.SkipEndpointValidation`                                         |
| `HttpClientAssertExtensions.ShowTokenInCurl`                                                 | `settings.ShowTokenInCurl`                                                |
| `HttpClientAssertExtensions.LogAction`                                                       | `settings.LogAction`                                                      |
| `HttpClientAssertExtensions.CustomAssertableHttpClient`                                      | register your own `IAssertableHttpClient` before `AddAssertableHttpClient` |
| `AssertObjectExtensions.DifferenceFunc` / `DifferenceFilter` / `OrderIndependentArrayFilter` | same names on `TestSdkSettings`                                           |
| `AssertObjectExtensions.WriteResponse`                                                       | `settings.WriteResponse`                                                  |
| `AssertObjectExtensions.ResponseFileFullPath`                                                | removed - it had no effect                                                |
| env var `AspNetCoreSimpleMsTestSdk__WriteResponse`                                           | `TestSdkSettings__WriteResponse`                                          |
| `Tables.TableFormatter`, `Outputs.Formatters.JsonTypeMismatchFormatter`                      | removed - internal helpers                                                |

Where to configure instead: `services.AddAssertableHttpClient(configuration, settings => ...)` - from the
`registerServices` callback of `ApiTestBase<T>` or in your own host. It is the only registration call; the
started host's provider is handed to the static asserts automatically.

Full details: [RELEASE-NOTES.md](RELEASE-NOTES.md).

**Why use `ComparisonStrategyBase<T>`?**

- Automatic type checking via `CanCompare()`
- Automatic casting to strongly-typed context
- Defensive validation built-in
- You only implement `CompareTyped()` with your comparison logic

**When NOT to use the base class:**

Don't use `ComparisonStrategyBase<T>` for fallback strategies that handle multiple types (like
`JsonComparisonStrategy`). Implement `ISpecificComparisonStrategy` directly instead.

---

## Architecture / design philosophy

### Snapshot-first, but API-focused

This SDK is not generic snapshot tooling with HTTP support bolted on. It is designed around ASP.NET Core API testing.

That is why the core experience centers on:

- full HTTP response snapshots
- deep object diffs
- request reproduction
- file-based scaling of test coverage

### Fail fast, fail with context

The assertion flow is pipeline-based:

1. status code validation
2. content-type validation
3. JSON structure validation
4. deep comparison (extensible via custom comparison strategies)

That means failures stop early and come with relevant context instead of a long tail of noisy assertions.

The comparison system uses a Strategy Pattern, making it extensible for custom types beyond the built-in JSON and string
comparisons.

### Contract drift should be obvious

Traditional tests often validate only the fields someone remembered to assert.

Snapshot testing flips that:

- if a field changes, you see it
- if a field disappears, you see it
- if a field is added, you see it
- if a header changes, you see it

That is exactly what you want for API regression safety.

### Type-safe endpoint validation

The SDK enforces type safety at the HTTP layer by distinguishing between compile-time types (`TResult`) and runtime
validation types (`ExpectedType`).

**Non-generic methods = NoContent endpoints (204):**

```csharp
// Non-generic signatures expect void response (204 NoContent)
await Client.AssertDeleteAsync("api/v1/items/123");
await Client.AssertPostAsync("api/v1/items", "NewItem.json");
await Client.AssertPutAsync("api/v1/items/123", "UpdatedItem.json");
await Client.AssertPatchAsync("api/v1/items/123", "PatchItem.json");
// → ExpectedType = typeof(void)
// → Validates endpoint returns 204 NoContent
```

**Generic methods = Typed responses (200, 201, etc.):**

```csharp
// Generic signatures expect typed responses (200 OK, 201 Created with body)
await Client.AssertDeleteAsync<DeleteItemResponse>("api/v1/items/123", 
                                                     "Expected.json");
await Client.AssertPostAsync<CreateItemResponse>("api/v1/items",
                                                  "NewItem.json",
                                                  "Expected.json");
await Client.AssertPutAsync<UpdateItemResponse>("api/v1/items/123",
                                                 "UpdatedItem.json",
                                                 "Expected.json");
await Client.AssertPatchAsync<PatchItemResponse>("api/v1/items/123",
                                                  "PatchItem.json",
                                                  "Expected.json");
// → ExpectedType = typeof(ResponseType)
// → Validates endpoint returns 2xx with response body
```

**Why this distinction matters:**

HTTP semantics demand different handling:

- **200 OK / 201 Created** = success with response body
- **204 NoContent** = success without response body

Using the wrong method signature catches real bugs:

```csharp
// ❌ Bug: Test expects void but endpoint returns 200 with body
await Client.AssertPostAsync("api/v1/items", "NewItem.json");
// → Validator Error: "Expected void, got CreateItemResponse"

// ✅ Fix: Use correct generic signature
await Client.AssertPostAsync<CreateItemResponse>("api/v1/items", 
                                                  "NewItem.json",
                                                  "Expected.json");
```

**Supported methods with NoContent variants:**

| HTTP Method | NoContent (204)       | With Response Body (200/201) |
|-------------|-----------------------|------------------------------|
| GET         | N/A (always has body) | `AssertGetAsync<T>()`        |
| **QUERY**   | N/A (always has body) | `AssertQueryAsync<T>()`      |
| POST        | `AssertPostAsync()`   | `AssertPostAsync<T>()`       |
| PUT         | `AssertPutAsync()`    | `AssertPutAsync<T>()`        |
| PATCH       | `AssertPatchAsync()`  | `AssertPatchAsync<T>()`      |
| DELETE      | `AssertDeleteAsync()` | `AssertDeleteAsync<T>()`     |

**Real-world examples:**

```csharp
// Command-style endpoint (no response needed)
await Client.AssertPostAsync("api/v1/notifications/send", "Notification.json");

// Update endpoint that returns updated entity
await Client.AssertPutAsync<User>("api/v1/users/123", 
                                   "UpdateUser.json", 
                                   "UpdatedUser.json");

// Partial update without response
await Client.AssertPatchAsync("api/v1/users/123/status", "StatusUpdate.json");

// Delete with confirmation response
await Client.AssertDeleteAsync<DeleteConfirmation>("api/v1/items/123", 
                                                     "DeletedItem.json");
```

This prevents:

- Tests passing with wrong expectations
- Refactoring breaking test contracts silently
- 200 vs 204 confusion
- Mismatch between `[ProducesResponseType]` and actual endpoint behavior

### Real behavior should be easy to turn into tests

The live traffic capture feature exists because good API tests often start with a real request. Recording that request
and response into reusable test assets is part of the design, not an afterthought.

---

## When to use this SDK

### Great fit

- REST API testing for ASP.NET Core
- integration tests with real HTTP behavior
- contract and regression testing
- large sets of request/response scenarios
- teams that want fast failure diagnosis
- APIs where headers and status matter as much as body shape

### Less ideal

- pure unit tests
- performance benchmarks
- load testing

---

## HTTP QUERY Method Support ([RFC 10008](https://datatracker.ietf.org/doc/html/rfc10008))

The SDK supports the new **HTTP QUERY** method standardized in RFC 10008. QUERY is designed for safe, cacheable queries
that can include a request body - bridging the gap between GET (no body) and POST (not safe/cacheable).

### Why HTTP QUERY?

The QUERY method addresses a long-standing limitation in HTTP:

- **GET** is perfect for simple queries but has no request body
- **POST** can send complex queries but isn't safe or cacheable
- **QUERY** gives you both: request body support with GET semantics

Perfect for complex search queries, GraphQL, database queries, or any scenario where query parameters are too limiting
but POST semantics don't fit.

### Query without request body (GET-like)

```csharp
[TestMethod]
public Task Should_Query_All_Users()
{
    return Client.AssertQueryAsync<IEnumerable<User>>(
        "api/v1/users",
        "ExpectedUsers.json");
}
```

### Query with request body (the main use case)

```csharp
[TestMethod]
public Task Should_Query_Users_With_Complex_Search()
{
    return Client.AssertQueryAsync<SearchResults>(
        "api/v1/users/search",
        "ComplexSearchRequest.json",
        "ExpectedResults.json");
}
```

Example search request body:

```json
{
  "filters": {
    "ageRange": { "min": 25, "max": 65 },
    "roles": ["Admin", "PowerUser"],
    "active": true
  },
  "sort": [
    { "field": "lastName", "direction": "asc" },
    { "field": "created", "direction": "desc" }
  ],
  "pagination": {
    "page": 1,
    "pageSize": 50
  }
}
```

### Error handling for QUERY

```csharp
[TestMethod]
public Task Should_Return_Error_For_Invalid_Query()
{
    return Client.AssertQueryAsErrorAsync<ProblemDetails>(
        "api/v1/users/search",
        "InvalidSearchRequest.json",
        "ExpectedError.json");
}
```

### Implementing QUERY endpoints

**Controller-based:**

```csharp
[AcceptVerbs("QUERY")]
[Route("search")]
[ProducesResponseType(typeof(IEnumerable<User>), 200)]
public IEnumerable<User> QueryUsers([FromBody] SearchRequest request)
{
    return _users.Where(u => /* search logic */);
}
```

**Minimal API:**

```csharp
app.MapMethods("api/v1/users/search", new[] { "QUERY" }, 
    ([FromBody] SearchRequest request) =>
    {
        var results = /* search logic */;
        return Results.Ok(results);
    })
    .WithName("queryUsers")
    .Produces<IEnumerable<User>>(StatusCodes.Status200OK);
```

### Benefits of QUERY over POST

1. **Semantic clarity**: QUERY signals a read-only operation
2. **Cacheability**: Responses can be cached like GET
3. **Safety**: No side effects, idempotent like GET
4. **Body support**: Complex queries without URL length limits
5. **Better REST semantics**: Read operations shouldn't use POST

### When to use QUERY vs GET vs POST

| Method    | Use When                      | Body  | Safe  | Cacheable |
|-----------|-------------------------------|-------|-------|-----------|
| **GET**   | Simple queries (query params) | ❌ No  | ✅ Yes | ✅ Yes     |
| **QUERY** | Complex queries (need body)   | ✅ Yes | ✅ Yes | ✅ Yes     |
| **POST**  | Creating/modifying data       | ✅ Yes | ❌ No  | ❌ No      |

The SDK makes QUERY a first-class citizen with the same full support as GET, POST, PUT, PATCH, and DELETE.

---

## Assert.That - AI-Friendly Assertions

The SDK includes a modern assertion library designed for both human readability and AI debuggability.

### Why `Assert.That.*`?

Traditional assertions give you a line number and a brief message. `Assert.That.*` gives you **structured failure
context** that makes debugging instant for humans and enables AI tools to understand test failures without guessing.

### Key features

- **Mandatory context**: Every assertion requires `because` (why) and `fix` (how to resolve) parameters
- **Rich structured output**: Failures include test location, problem description, details, context, and suggested fixes
- **Automatic variable capture**: Uses `CallerArgumentExpression` to show actual code expressions
- **Organized by category**: Boolean, Numeric, String, Collection, DateTime, Exception assertions
- **Human-first, AI-ready**: Beautiful console output with optional JSON serialization for tooling

### Example

```csharp
Assert.That.IsTrue(user.IsActive && user.IsVerified,
    because: "Active and verified users should have full access",
    fix: "Activate the user account in the admin panel");
```

### Failure output

```plaintext
══════════════════════════════════════════════════════════════
⚠️  CONDITION FAILED - EXPECTED TRUE
══════════════════════════════════════════════════════════════

📦 Test Information
──────────────────────────────────────────────────────────────
File     : UserTests.cs:42
Method   : Should_Grant_Access_To_Active_Users
Condition: user.IsActive && user.IsVerified

⚠️ Problem
──────────────────────────────────────────────────────────────
Expected condition to be TRUE but it was FALSE.

📊 Details
──────────────────────────────────────────────────────────────
Condition  : user.IsActive && user.IsVerified
Result     : False
Expected   : True

💭 Context (Why)
──────────────────────────────────────────────────────────────
Active and verified users should have full access

✅ Suggested Fix (How)
──────────────────────────────────────────────────────────────
Activate the user account in the admin panel

Additional suggestions:
  • Review the logic in 'user.IsActive && user.IsVerified' to ensure it returns true
  • Check the values being compared in the condition
  • Verify that prerequisites for this condition are met

══════════════════════════════════════════════════════════════
```

### Available assertions

| Category           | Methods                                                                                                      | Use For                             |
|--------------------|--------------------------------------------------------------------------------------------------------------|-------------------------------------|
| **Boolean**        | `IsTrue`, `IsFalse`                                                                                          | Condition checks                    |
| **Null**           | `IsNull`, `IsNotNull`                                                                                        | Null reference validation           |
| **Equality**       | `AreEqual`, `AreNotEqual`, `AreSame`, `AreNotSame`                                                           | Value and reference comparison      |
| **Type**           | `IsOfType`, `IsNotOfType`, `IsAssignableTo`, `IsNotAssignableTo`                                             | Exact type vs. assignability        |
| **Numeric**        | `IsGreaterThan`, `IsGreaterThanOrEqual`, `IsLessThan`, `IsLessThanOrEqual`, `IsInRange`, `IsOutOfRange`       | Number validation                   |
| **Numeric (sign)** | `IsPositive`, `IsNegative`, `IsZero`, `IsEven`, `IsOdd`                                                      | Sign and parity checks              |
| **Tolerance**      | `IsCloseTo`                                                                                                  | Floating-point comparison           |
| **String**         | `IsEmpty`, `IsNotEmpty`, `IsNullOrEmpty`, `IsNotNullOrEmpty`, `IsNullOrWhiteSpace`, `IsNotNullOrWhiteSpace`   | Emptiness validation                |
| **String content** | `Contains`, `DoesNotContain`, `StartsWith`, `EndsWith`, `Matches`, `DoesNotMatch`, `HasLength`, `HasLengthInRange` | Content and length validation  |
| **Collection**     | `IsEmpty`, `IsNotEmpty`, `Contains`, `DoesNotContain`, `ContainsAll`, `ContainsAny`, `AreEquivalent`          | Collection content                  |
| **Collection**     | `HasCount`, `HasCountGreaterThan`, `HasCountInRange`, `Single`, `Any`, `All`, `None`                          | Count and predicate checks          |
| **Exception**      | `Throws`, `ThrowsAsync`, `ThrowsExactly`, `ThrowsExactlyAsync`, `ThrowsWithMessage`, `ThrowsWithMessageAsync` | Exception behavior                  |
| **Exception**      | `DoesNotThrow`, `DoesNotThrowAsync`                                                                          | Absence of exceptions               |
| **DateTime**       | `IsAfter`, `IsBefore`, `IsInRange`, `IsCloseTo`, `IsUtc`, `IsLocal`, `IsUnspecified`                         | Date/time validation                |
| **DateTimeOffset** | `IsAfter`, `IsBefore`, `IsInRange`, `IsCloseTo`, `HasOffset`, `IsUtc`, `IsLocal`                             | Timezone-aware date/time validation |
| **Object diff**    | `ObjectsAreEqual`                                                                                            | Deep comparison with `MemberPath`   |
| **Escape hatch**   | `Fail`                                                                                                       | Explicit failure with context       |

`Throws*` and `DoesNotThrow*` come in sync and async pairs — use the `…Async` variants for
`Func<Task>` so the exception is observed instead of swallowed by an unawaited task.

### Why not `AiAssert.*`?

The `because` and `fix` parameters make assertions self-documenting. The structured output format is already
AI-parseable. Creating a separate `AiAssert` namespace would fragment the API and create confusion about when to use
which.

**Single API, dual benefit**: Write once, debug easily (human), parse reliably (AI).

---

## Output Modes: Human, AI, and Hybrid

The SDK supports three output modes to optimize assertion failure output for different consumers. Configure the mode via environment variable to control how test failures are formatted.

### Available Modes

| Mode       | Description                                  | Output Format          | Use Case                                  |
|------------|----------------------------------------------|------------------------|-------------------------------------------|
| **Human**  | Beautiful console output (default)           | Formatted text         | Local development, manual debugging       |
| **AI**     | Structured JSON for machine parsing          | JSON                   | AI agents, automated debugging tools      |
| **Hybrid** | Both human-readable and JSON simultaneously  | Text + JSON            | Teams using both manual and AI workflows  |

### Configuration

Configure the output mode via environment variable or configuration file:

**Environment Variable:**

```bash
# PowerShell
$env:TestSdkSettings__OutputMode = "Ai"

# Bash
export TestSdkSettings__OutputMode=Ai

# Windows Command Prompt
set TestSdkSettings__OutputMode=Ai
```

**Configuration File (appsettings.json):**

```json
{
  "TestSdkSettings": {
    "OutputMode": "Ai"
  }
}
```

Valid values:
- `Human` - Human-readable formatted output (default)
- `Ai` - Structured JSON output
- `Hybrid` - Both formats combined

The mode applies to the api asserts and to every value assert with `because` / `fix` (`Assert.That.AreEqual`,
`IsNull`, `Contains`, ...). For the value asserts the JSON carries `errorCode`, `title`, `problem`, `details`,
`because`, `suggestedFix` and `alternativeFixes` plus the test location (`project`, `class`, `method`, `file`, `line`).

### Human Mode (Default)

The traditional beautiful console output optimized for human debugging:

```plaintext
══════════════════════════════════════════════════════════════
📸 SNAPSHOT MISMATCH
══════════════════════════════════════════════════════════════

⚠️ Failure Details
──────────────────────────────────────────────────────────────
JSON values differ from the expected snapshot.

📦 Test Information
──────────────────────────────────────────────────────────────
Project    : MinimalApi.Test
Class      : MinimalApi.Test.Api.Persons.PersonEndpointsTests
Method     : Should_Create_Person
Line       : 65
File       : file:///D:/path/to/test.cs:65

🔍 Differences (Count 1)
──────────────────────────────────────────────────────────────
┌────────────────────┬──────────┬───────────────┬─────────────────┐
│ MemberPath         │ Expected │ Actual        │ MismatchType    │
├────────────────────┼──────────┼───────────────┼─────────────────┤
│ content.value.name │ Goku     │ Son           │ ValueDifference │
└────────────────────┴──────────┴───────────────┴─────────────────┘

✅ Suggested Fix
──────────────────────────────────────────────────────────────
Update the expected value at path 'content.value.name' from 'Goku' to 'Son'.

══════════════════════════════════════════════════════════════
```

### AI Mode

Structured JSON output optimized for AI agents and automated debugging tools:

```json
{
  "errorCode": "HTTP_SNAPSHOT_MISMATCH",
  "severity": "error",
  "project": "MinimalApi.Test",
  "class": "MinimalApi.Test.PersonEndpointsTests",
  "method": "Should_Create_Person",
  "file": "D:\\path\\to\\test.cs",
  "line": 65,
  "expectedType": "MinimalApi.Models.Person",
  "actualType": "MinimalApi.Models.Person",
  "differences": [
    {
      "path": "content.value.name",
      "expected": "Goku",
      "actual": "Son",
      "mismatchType": "ValueDifference"
    }
  ],
  "expectedJson": "{\"content\":{\"value\":{\"name\":\"Goku\",...}}}",
  "actualJson": "{\"content\":{\"value\":{\"name\":\"Son\",...}}}",
  "suggestedFix": "Update the expected value at path 'content.value.name' from 'Goku' to 'Son'.",
  "httpMethod": "POST",
  "url": "http://localhost/api/v1/persons",
  "statusCode": "Created",
  "httpFailureType": "SnapshotMismatch",
  "expectedStatusCode": "Created",
  "actualStatusCode": "Created"
}
```

### Error Codes in AI Mode

The AI mode includes structured error codes for precise categorization:

| Error Code                       | Meaning                                      |
|----------------------------------|----------------------------------------------|
| `HTTP_STATUS_CODE_MISMATCH`      | HTTP status code differs from expectation    |
| `HTTP_SCHEMA_MISMATCH`           | Response structure differs (breaking change) |
| `HTTP_SNAPSHOT_MISMATCH`         | Response values differ from snapshot         |
| `HTTP_CONTENT_TYPE_MISMATCH`     | Content-Type header mismatch                 |
| `HTTP_ASSERTION_FAILED`          | General HTTP assertion failure               |
| `OBJECT_COMPARISON_FAILED`       | Object comparison failed (non-HTTP)          |
| `VALUE_COMPARISON_FAILED`        | Primitive value comparison failed            |

### Hybrid Mode

Combines both human-readable and JSON output. Perfect for teams using both manual debugging and AI-assisted workflows:

```plaintext
══════════════════════════════════════════════════════════════
📸 SNAPSHOT MISMATCH
══════════════════════════════════════════════════════════════
[... human-readable output ...]

──────────────────────────────────────────────────────────────
🤖 AI-PARSEABLE OUTPUT
──────────────────────────────────────────────────────────────
{
  "errorCode": "HTTP_SNAPSHOT_MISMATCH",
  "severity": "error",
  [... JSON output ...]
}
══════════════════════════════════════════════════════════════
```

### When to Use Each Mode

**Human Mode:**
- Local development
- Manual debugging
- CI/CD logs meant for developers
- Traditional test-driven development workflows

**AI Mode:**
- AI-assisted test fixing
- Automated debugging tools
- Machine learning pipelines
- Integration with LLM-based code assistants
- CI/CD integration with automated fix suggestions

**Hybrid Mode:**
- Teams transitioning to AI-assisted workflows
- Debugging sessions where both manual and automated analysis are needed
- Training AI models while maintaining human-readable logs
- Preserving both formats for compliance or audit trails

### CI/CD Integration

Configure the output mode in your CI/CD pipeline:

**GitHub Actions:**
```yaml
- name: Run Tests
  env:
    TestSdkSettings__OutputMode: Ai
  run: dotnet test
```

**Azure DevOps:**
```yaml
- task: DotNetCoreCLI@2
  inputs:
    command: 'test'
  env:
    TestSdkSettings__OutputMode: Ai
```

**Jenkins:**
```groovy
environment {
    TestSdkSettings__OutputMode = 'Ai'
}
```

### Benefits for AI Agents

The AI mode enables AI agents to:

1. **Precise error identification** - Structured error codes instead of parsing text
2. **Exact path resolution** - Direct `MemberPath` access for targeted fixes
3. **Type information** - Full type names for better code understanding
4. **Contextual fixes** - Suggested fix strings optimized for AI interpretation
5. **HTTP context** - Complete request/response information for API debugging
6. **Batch processing** - JSON arrays of differences for bulk analysis

---

## Output Rendering: Graphics and Plain Text

`OutputMode` picks WHAT a failure says, `OutputRendering` picks how it LOOKS. Both combine freely.

| Rendering     | Colours (ANSI) | Emojis | Use Case                                                          |
|---------------|----------------|--------|-------------------------------------------------------------------|
| **Auto**      | RELEASE only   | yes    | Default - unchanged behavior, see below                           |
| **Graphics**  | always         | yes    | Colour also in a DEBUG build, e.g. a terminal-only local run      |
| **PlainText** | never          | never  | CI pipelines that publish the TRX file as a Markdown test summary |

`Auto` decides per consumer test assembly: a DEBUG build or an attached debugger gets emojis without colour (the
Visual Studio Test Explorer shows ANSI codes as raw characters), everything else gets colour and emojis.

**Why PlainText exists:** the VSTest TRX logger (`--logger trx`) writes characters that are invalid in XML as
literal text - ESC becomes `\u001b`, every emoji becomes its two escaped surrogate halves. A summary built from the
TRX (e.g. `dorny/test-reporter`) then shows

```plaintext
\u001b[1;31m\ud83d\udccb SCHEMA MISMATCH\u001b[0m
```

instead of the header. `PlainText` keeps the layout - borders, tables, sections - and drops only colour and emojis.
Symbols that carry information on their own become ASCII (`yes`/`no` in a match column, `>>` at the failing line).
The job log loses its colours in exchange; the message is one string for both targets.

```yaml
# GitHub Actions
- name: Run Tests
  env:
    TestSdkSettings__OutputRendering: PlainText
  run: dotnet test --logger trx
```

```json
{
  "TestSdkSettings": {
    "OutputRendering": "PlainText"
  }
}
```

## Fluent Assert API

A declarative, type-safe fluent API for HTTP contract testing. A test reads like the endpoint contract it
verifies. Server side first, then the test that checks it.

Endpoint (`src/MinimalApi/Api/Persons/V1/Create/Endpoint/CreatePersonEndpoint.cs`, trimmed):

```csharp
routeBuilder.MapPost("persons", (Person person) =>
            {
                if (string.IsNullOrWhiteSpace(person.Name))
                {
                    return Results.BadRequest(new { StatusCode = 400, Message = "Invalid request" });
                }

                return Results.Created($"persons/{person.Id}", person);
            })
            .Accepts<Person>(MediaTypeNames.Application.Json)
            .Produces<Person>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
```

Test (`src/MinimalApi.Test/Api/Persons/V1/Create/PersonCreateTests_Fluent.cs`, trimmed):

```csharp
await Client.AssertPost("api/v1/persons")
    .Accepts(person)                                // request contract
    .Produces<Person>(HttpStatusCode.Created)       // status + response type
    .ExpectedResponse(expectedPerson)               // expected content
    .ExecuteAsync();                                // the only terminal
```

How the two line up:

| Endpoint                                          | Fluent test                                                     |
|---------------------------------------------------|-----------------------------------------------------------------|
| `MapPost("persons")`                              | `AssertPost("api/v1/persons")`                                  |
| `(Person person)` / `.Accepts<Person>(...)`       | `.Accepts(person)`                                              |
| `.Produces<Person>(StatusCodes.Status201Created)` | `.Produces<Person>(HttpStatusCode.Created)`                     |
| `Results.Created(..., person)` (response body)    | `.ExpectedResponse(expectedPerson)`                             |
| `.Produces<ProblemDetails>(400)`                  | separate test with invalid input, see below                     |

One test covers one path. The chain above is the 201 success path. The 400 path needs its own test with an
invalid body (e.g. an empty `Name`). Its fluent error chain is on the roadmap, so use the classic
`AssertPostAsErrorAsync<T>()` for it until then.

What it offers:

- **Entry points** — `AssertPost`, `AssertGet`, `AssertPut`, `AssertPatch`, `AssertDelete`, `AssertQuery`,
  `AssertOptions` on `HttpClient`.
- **Endpoint-mirroring vocabulary** — `Accepts` / `Produces` / `ExpectedResponse` line up with ASP.NET Core
  Minimal API metadata.
- **Type-state builder** — the builders guide you: comparison config (`IgnoreProperty`, `IgnorePaths`,
  `IgnoreDifferencesWhere`, `FilterDifferences`, `FilterResponse`, `WriteSnapshot`) is only reachable *after* an
  expected response, and `Accepts…` only on POST/PUT/PATCH/QUERY and only once — `AssertGet(url).Accepts(…)` and
  `.Accepts(a).Accepts(b)` do not compile. A parameter or header name given twice fails at once with a what/why/fix
  message.
- **Analyzer-protected terminal** — a forgotten `ExecuteAsync()` is a build error (`MSTESTSDK001`), not a
  silently green test. A code fix appends the missing terminal. A forgotten `WriteSnapshot()` is reported in
  Release builds (`MSTESTSDK003`).
- **Precise, type-safe property ignore** — `.IgnoreProperty(p => p.Address.Street)` ignores exactly that
  path (not every `street`), honoring `[JsonPropertyName]`; `p => p.Emails.Select(e => e.EmailAddress)` covers
  every element.
- **Three input shapes each** — object, raw JSON string, or embedded file: `Accepts` /
  `AcceptsFromJsonString` / `AcceptsFromEmbeddedJson`, and the matching `ExpectedResponse…` trio.
- **Placeholders, query and headers** — `WithParameter`, `WithParameters` (tuples or an object),
  `WithQueryParameter` (URL-encoded, `null` skipped, collections repeat the key), `WithHeader`.
- **Per-request credentials** — `WithBearerToken(token)` / `WithoutAuthorization()` set the `Authorization` header
  on the request only; a client shared by the whole session (and by parallel tests) keeps its own token.
- **Body-less path** — `Produces(HttpStatusCode.Created)` without `<T>` asserts the status, no type or body. The
  route is still validated: a misspelled url or a wrong verb is "endpoint not found", not a green 404 / 405
  (`.Produces(…).SkipEndpointValidation()` for a deliberately unknown route).

Still on the roadmap:

- **Error-response chains** — the `AsErrorAsync` equivalents.
- **Property predicates** — `.MatchesProperty(p => p.Id, id => id != Guid.Empty)`.
- **Endpoint metadata assertions** — `Client.AssertEndpoint(...)` to verify names, tags, auth, produced
  responses and more, without sending a request.

Full method reference:

```csharp
await Client.AssertPost("api/v1/persons")
            .AcceptsFromEmbeddedJson("CreatePersonParameterized.json")
            .WithParameters(("Name", "Son"), ("Age", 42))   // $Name$ / $Age$ substitution
            .WithHeader("X-Correlation-Id", "test-42")
            .Produces<Person>(HttpStatusCode.Created)
            .ExpectedResponseFromEmbeddedJson("CreatePerson.json")
            .IgnoreProperty(p => p.Id)
            .IgnoreDifferencesWhere(d => d.MemberPath.Contains("timestamp"))
            .ExecuteAsync();
```

The fluent API ships in the regular package (10.1+) next to the classic `AssertPostAsync<T>(…)` API — both
run the same pipeline, so they can be mixed while migrating.

```sh
dotnet add package AspNetCore.Simple.MsTest.Sdk
```

Full walkthrough, the complete method idea collection, and design notes:
[`FluentAssertions/HOWTO.md`](src/AspNetCore.Simple.MsTest.Sdk/FluentAssertions/HOWTO.md) ·
[`README.md`](src/AspNetCore.Simple.MsTest.Sdk/FluentAssertions/README.md) ·
[`DESIGN_VISION.md`](src/AspNetCore.Simple.MsTest.Sdk/FluentAssertions/DESIGN_VISION.md).

---

## Claude Code skill in the package

The packages ship a [Claude Code skill](https://code.claude.com/docs/en/skills) that teaches an AI assistant how to write
and fix tests with the exact version you reference: `aspnetcore-simple-mstest-sdk` (MsTest package) and
`aspnetcore-simple-xunit-v3-sdk` (XUnit package). Tell the build where your repository root is, once, in the
`Directory.Build.props`:

```xml
<PropertyGroup>
  <ClaudeSkillsRoot>$(MSBuildThisFileDirectory)</ClaudeSkillsRoot>
</PropertyGroup>
```

The next `dotnet build` copies the skill to `.claude/skills/`. Add `.claude/skills/aspnetcore-simple-*/` to your
`.gitignore`, it is build output. Details: [docu/claude-skills-in-nuget.md](docu/claude-skills-in-nuget.md).

---

## Contributing

This SDK is battle-tested in production environments.

Repository: `https://github.com/RenePeuser/AspNetCore.Simple.MsTest.Sdk`

---

## License

Copyright 2021-2026 (c) Rene Peuser.

Licensed under the [Apache License 2.0](License.txt).
