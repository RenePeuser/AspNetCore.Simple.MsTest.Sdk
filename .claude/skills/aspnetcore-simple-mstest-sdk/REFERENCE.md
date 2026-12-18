# Reference

Failure types, settings, output modes and the `Assert.That` list of the AspNetCore.Simple test sdk.

## Failure types

| Failure | Cause | Typical resolution |
|---|---|---|
| SNAPSHOT MISMATCH | Json values differ | API logic changed: fix the code, or re-record the snapshot if the change is intended. Volatile value: ignore it (`IgnoreProperty`, `differenceFilter`). |
| SCHEMA MISMATCH | Structure differs (property added/removed/typed differently) | Contract change, potentially breaking. Confirm it is intended, then re-record. |
| UNEXPECTED STATUS CODE | Status differs from the expected one | Wrong test expectation or wrong endpoint behavior; check the printed `curl`. |
| CONTENT TYPE MISMATCH | Response is not json (HTML error page, XML) | The call went to the wrong route or an exception page answered. |
| ASSERT METHOD MISMATCH | Success assert used with an error status, or vice versa | Switch between `AssertXAsync<T>` and `AssertXAsErrorAsync<T>` (fluent: `Produces` with the right status). |
| HTTP RESPONSE TYPE MISMATCH | `<T>` of the test does not match the endpoint's declared `Produces<T>` | Fix `<T>` or the endpoint metadata. |
| ENDPOINT NOT FOUND | Url or verb is not a registered route | Fix the url/verb; `skipEndpointValidation` only for deliberately unregistered routes. |
| MISSING REGISTRATION | `AddAssertableHttpClient` was never called in the host under test | Use `ApiTestBase<T>` or register it in your own factory. |

Every failure has the same layout: header, failure details, test info (clickable file link), HTTP context, problem
details, suggested fix, curl command.

## Supported

HTTP methods: GET, QUERY (RFC 10008, with body), POST, PUT, PATCH, DELETE, OPTIONS (`AssertOptionsAsync`, compares
`Allow` and `Content-*` headers). Content: `application/json` (`.json` snapshots) and `text/plain` (`.txt`).
Not supported: form-urlencoded, binary, streaming, websockets.

**XML apis:** the sdk detects XML by itself (request: raw `<...` payload, Content-Type header, endpoint metadata, input formatters; response: Content-Type). An XML api is tested with `*.xml` files, never `*.json`: payload files (`Requests/Person.xml`) and snapshot files (`Responses/Person.xml`) hold exactly the XML that is sent and received - the snapshot is the body only, no status or headers. A file of the wrong format fails before or right after the call and names the file that fits. Write response records the XML body. Fluent names such as `AcceptsFromEmbeddedJson` / `ExpectedResponseFromEmbeddedJson` take `*.xml` files, too. Inline objects (`Accepts(obj)`) work for both formats.

**File upload:** `AcceptsMultipart(form => form.WithField(..).WithJson(..).WithFile(..).WithEmbeddedFile(..))`; the curl shows the form as `--form`. `{param}` placeholders are not replaced in form parts.

```csharp
// XML api: Requests/CreatePersonFull.xml and Responses/CreatePersonFull.xml hold exactly the XML (body only)
await Client.AssertPost("api/v1/persons")
            .AcceptsFromEmbeddedJson("CreatePersonFull.xml")
            .Produces<Person>(HttpStatusCode.OK)
            .ExpectedResponseFromEmbeddedJson("CreatePersonFull.xml")
            .ExecuteAsync();

await Client.AssertPostAsync<Person>("api/v1/persons", "CreatePersonFull.xml", "CreatePersonFull.xml"); // native, one line

// File upload
await Client.AssertPost("api/v1/documents")
            .AcceptsMultipart(form => form.WithField("description", "Contract")
                                          .WithJson("metadata", new DocumentMetadata("legal", ["signed"]))
                                          .WithFile("file", bytes, "hello.txt"))
            .Produces<DocumentUploadResponse>(HttpStatusCode.OK)
            .ExpectedResponse(expected)
            .ExecuteAsync();
```

## TestSdkSettings

Precedence, lowest first: defaults, `appsettings.json` / environment (section `TestSdkSettings`), code
(`services.AddAssertableHttpClient(configuration, settings => { ... })`). Environment: `TestSdkSettings__OutputMode=Ai`.

| Setting | Default | Meaning |
|---|---|---|
| `OutputMode` | `Human` | `Human`, `Ai` (json), `Hybrid` (text + json) |
| `OutputRendering` | `Auto` | `Auto`, `Graphics`, `PlainText` (no colour/emoji, for TRX based CI summaries) |
| `ResponseFolderName` / `RequestFolderName` | `Responses` / `Requests` | Snapshot folders |
| `VolatileHeaderNames` | built in list | Headers ignored in the comparison |
| `WriteResponse` | `false` | Record every snapshot (Debug builds only) |
| `SkipEndpointValidation` | `false` | Skip endpoint validation for every assert |
| `ShowTokenInCurl` | `false` | Print the bearer token in curl instead of masking it |
| `JsonSerializerOptions` | camelCase, enums as strings | The api's json options (code only) |
| `DifferenceFunc` / `DifferenceFilter` | keep all | Global transform / predicate over the differences (code only) |
| `OrderIndependentArrayFilter` | `null` | Arrays compared as sets (code only) |
| `LogAction` | `Console.WriteLine` | Where curl and diagnostics go (code only) |

Per-assert parameters: `differenceFilter:`, `differenceFunc:`, `skipEndpointValidation:`, `writeResponse:`.

## Output modes

`Ai` writes structured json with an error code: `HTTP_STATUS_CODE_MISMATCH`, `HTTP_SCHEMA_MISMATCH`,
`HTTP_SNAPSHOT_MISMATCH`, `HTTP_CONTENT_TYPE_MISMATCH`, `HTTP_ASSERTION_FAILED`, `OBJECT_COMPARISON_FAILED`,
`VALUE_COMPARISON_FAILED`. Prefer `Ai` or `Hybrid` when an agent reads the test output.

## Assert.That

All assertions take `because:` and `fix:`; both are mandatory.

| Category | Methods |
|---|---|
| Boolean | `IsTrue`, `IsFalse` |
| Null | `IsNull`, `IsNotNull` |
| Equality | `AreEqual`, `AreNotEqual`, `AreSame`, `AreNotSame` |
| Type | `IsOfType`, `IsNotOfType`, `IsAssignableTo`, `IsNotAssignableTo` |
| Numeric | `IsGreaterThan`, `IsGreaterThanOrEqual`, `IsLessThan`, `IsLessThanOrEqual`, `IsInRange`, `IsOutOfRange`, `IsPositive`, `IsNegative`, `IsZero`, `IsEven`, `IsOdd` |
| Tolerance | `IsCloseTo` |
| String | `IsEmpty`, `IsNotEmpty`, `IsNullOrEmpty`, `IsNotNullOrEmpty`, `IsNullOrWhiteSpace`, `IsNotNullOrWhiteSpace`, `Contains`, `DoesNotContain`, `StartsWith`, `EndsWith`, `Matches`, `DoesNotMatch`, `HasLength`, `HasLengthInRange` |
| Collection | `IsEmpty`, `IsNotEmpty`, `Contains`, `DoesNotContain`, `ContainsAll`, `ContainsAny`, `AreEquivalent`, `HasCount`, `HasCountGreaterThan`, `HasCountInRange`, `Single`, `Any`, `All`, `None` |
| Exception | `Throws`, `ThrowsAsync`, `ThrowsExactly`, `ThrowsExactlyAsync`, `ThrowsWithMessage`, `ThrowsWithMessageAsync`, `DoesNotThrow`, `DoesNotThrowAsync` |
| DateTime / DateTimeOffset | `IsAfter`, `IsBefore`, `IsInRange`, `IsCloseTo`, `IsUtc`, `IsLocal`, `IsUnspecified` (DateTime), `HasOffset` (DateTimeOffset) |
| Object diff | `ObjectsAreEqual` (deep comparison with `MemberPath`) |
| Escape hatch | `Fail` |

Use the `...Async` exception asserts for `Func<Task>`, otherwise the exception is swallowed by an unawaited task.
