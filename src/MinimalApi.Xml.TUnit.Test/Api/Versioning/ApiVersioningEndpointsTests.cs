using System.Net;
using System.Threading.Tasks;
using TUnit.Assertions.Exceptions;

namespace MinimalApi.Xml.TUnit.Test.Api.Versioning
{
    /// <summary>
    ///     V1 and V2 run side by side: "versioning/number" exists once per version, "versioning/shared"
    ///     is one handler mapped to both. Endpoint validation has to tell them apart by the version each
    ///     endpoint is mapped to, not by the versions the whole version set declares ("1, 2").
    /// </summary>
    [Category("TUnit Minimal Api")]
    [Category("TUnit Api Versioning")]
    public class ApiVersioningEndpointsTests : ApiTestBase
    {
        [Test]
        public Task Same_Route_In_V1_Resolves_The_V1_Endpoint()
        {
            return Client.AssertGetAsync<int>("api/v1/versioning/number", expectedResult: "1");
        }

        [Test]
        public Task Same_Route_In_V2_Resolves_The_V2_Endpoint()
        {
            return Client.AssertGetAsync("api/v2/versioning/number", "one");
        }

        [Test]
        public Task Endpoint_Mapped_To_V1_And_V2_Is_Found_Under_V1()
        {
            return Client.AssertGetAsync<int>("api/v1/versioning/shared", expectedResult: "7");
        }

        [Test]
        public Task Endpoint_Mapped_To_V1_And_V2_Is_Found_Under_V2()
        {
            return Client.AssertGetAsync<int>("api/v2/versioning/shared", expectedResult: "7");
        }

        [Test]
        public Task Endpoint_Without_Mapping_Is_Found_Under_V1()
        {
            return Client.AssertGetAsync<int>("api/v1/versioning/implicit", expectedResult: "9");
        }

        [Test]
        public Task Endpoint_Without_Mapping_Is_Found_Under_V2()
        {
            return Client.AssertGetAsync<int>("api/v2/versioning/implicit", expectedResult: "9");
        }

        [Test]
        public async Task V1_Response_Type_Is_Not_Accepted_For_The_V2_Endpoint()
        {
            var exception = await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGetAsync<int>("api/v2/versioning/number", expectedResult: "1"),
                                                                                        because: "V2 of 'versioning/number' declares string, only V1 declares int. Accepting <int> under V2 means validation looked at the V1 endpoint - the version in the url was ignored.",
                                                                                        fix: "Check that EndpointInfoParser creates one EndpointInfo per version an endpoint is mapped to (MapToApiVersion) instead of the first version of the version set.")
                                        .ConfigureAwait(false);

            Assert.Expect.Contains(exception.Message,
                                 "HTTP RESPONSE TYPE MISMATCH",
                                 because: "The V2 endpoint exists - the only thing wrong is the expected type. ENDPOINT NOT FOUND or AMBIGUOUS ENDPOINT MATCH would mean the V1 and V2 endpoints were not told apart.",
                                 fix: "Check that ExtractMappedApiVersions prefers the endpoint model of ApiVersionMetadata over the api model.");
        }

        [Test]
        public async Task V2_Response_Type_Is_Not_Accepted_For_The_V1_Endpoint()
        {
            var exception = await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGetAsync("api/v1/versioning/number", "one"),
                                                                                        because: "V1 of 'versioning/number' declares int, only V2 declares string. Accepting <string> under V1 means validation looked at the V2 endpoint.",
                                                                                        fix: "Check that the version an endpoint is mapped to (MapToApiVersion) decides which EndpointInfo the url resolves to.")
                                        .ConfigureAwait(false);

            Assert.Expect.Contains(exception.Message,
                                 "HTTP RESPONSE TYPE MISMATCH",
                                 because: "The V1 endpoint exists - the only thing wrong is the expected type.",
                                 fix: "Check that the V1 endpoint is registered with ApiVersion 1 only.");
        }

        [Test]
        public async Task Version_The_Version_Set_Does_Not_Declare_Is_Not_Found()
        {
            var exception = await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGetAsync<int>("api/v3/versioning/shared", expectedResult: "7"),
                                                                                        because: "The version set declares V1 and V2 only. Finding a V3 endpoint means the versions are not taken from the declaration at all.",
                                                                                        fix: "Check that EndpointInfoParser only emits EndpointInfos for the versions an endpoint is mapped to.")
                                        .ConfigureAwait(false);

            Assert.Expect.Contains(exception.Message,
                                 "ENDPOINT NOT FOUND",
                                 because: "There is no V3 at all - the report has to say the endpoint does not exist rather than complain about types.",
                                 fix: "Check that the endpoint lookup compares the requested version with the version of each EndpointInfo.");
        }

        // ── Fluent ──────────────────────────────────────────────────────────────────────

        [Test]
        public Task Fluent_Same_Route_In_V1_Resolves_The_V1_Endpoint()
        {
            return Client.AssertGet("api/v1/versioning/number")
                         .Produces<int>(HttpStatusCode.OK)
                         .ExpectedResponse(1)
                         .ExecuteAsync();
        }

        [Test]
        public Task Fluent_Same_Route_In_V2_Resolves_The_V2_Endpoint()
        {
            return Client.AssertGet("api/v2/versioning/number")
                         .Produces<string>(HttpStatusCode.OK)
                         .ExpectedResponse("one")
                         .ExecuteAsync();
        }

        [Test]
        public Task Fluent_Endpoint_Mapped_To_V1_And_V2_Is_Found_Under_V2()
        {
            return Client.AssertGet("api/v2/versioning/shared")
                         .Produces<int>(HttpStatusCode.OK)
                         .ExpectedResponse(7)
                         .ExecuteAsync();
        }

        [Test]
        public async Task Fluent_V1_Response_Type_Is_Not_Accepted_For_The_V2_Endpoint()
        {
            var exception = await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGet("api/v2/versioning/number")
                                                                                                    .Produces<int>(HttpStatusCode.OK)
                                                                                                    .ExpectedResponse(1)
                                                                                                    .ExecuteAsync(),
                                                                                        because: "The fluent chain must validate against the same per-version endpoint as the classic api: V2 declares string, so <int> has to be refused.",
                                                                                        fix: "Check that the fluent builder hands the url to the same ApiVersionResolver / EndpointProvider path as AssertGetAsync.")
                                        .ConfigureAwait(false);

            Assert.Expect.Contains(exception.Message,
                                 "HTTP RESPONSE TYPE MISMATCH",
                                 because: "The V2 endpoint exists - only the expected type is wrong.",
                                 fix: "Check that V1 and V2 of 'versioning/number' are separate EndpointInfos.");
        }
    }
}