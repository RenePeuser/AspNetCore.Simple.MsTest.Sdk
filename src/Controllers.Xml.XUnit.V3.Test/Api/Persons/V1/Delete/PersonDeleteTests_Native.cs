using System;
using System.Net;
using System.Threading.Tasks;
using Controllers.Xml.Api.Persons;
using Xunit;

namespace Controllers.Xml.XUnit.V3.Test.Api.Persons.V1.Delete
{
    /// <summary>
    /// Native API tests for DELETE /api/v1/persons endpoints.
    /// Tests both 204 NoContent and 200 OK with response body variants.
    /// </summary>
    [Trait("XUnit Controller", "")]
    [Trait("XUnit DELETE", "")]
    public partial class PersonDeleteTests : ApiTestBase
    {
        // ============================================================
        // DELETE - 204 No Content (without response body)
        // ============================================================

        [Fact]
        [Trait("XUnit Native", "")]
        public Task Native_Should_Delete_Person_NoContent()
        {
            // Non-generic AssertDeleteAsync expects 204 NoContent by default
            return Client.AssertDeleteAsync("api/v1/persons/1");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        public Task Native_Should_Delete_Person_NoContent_With_Explicit_Status_Code()
        {
            // Explicit 204 validation
            return Client.AssertDeleteAsync("api/v1/persons/1",
                                            expectedHttpStatusCode: HttpStatusCode.NoContent);
        }

        // ============================================================
        // DELETE - 200 OK with Response Body
        // ============================================================

        [Fact]
        [Trait("XUnit Native", "")]
        public Task Native_Should_Delete_Person_With_Response()
        {
            // Generic AssertDeleteAsync<T> expects typed response with 200 OK
            return Client.AssertDeleteAsync<DeletePersonResponse>("api/v1/persons/1/with-response",
                                                                  "DeletePersonWithResponse.xml",
                                                                  parameters: [("$DeletedAt$", DateTime.UtcNow)]);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        public Task Native_Should_Delete_Person_With_Response_Ignore_Response_Content()
        {
            // Just validate endpoint exists and returns correct type, ignore response content
            return Client.AssertDeleteAsync<DeletePersonResponse>("api/v1/persons/1/with-response");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        public Task Native_Should_Delete_Person_With_Response_Ignore_With_Explicit_Status()
        {
            // Validate endpoint + explicit status code, ignore response content
            return Client.AssertDeleteAsync<DeletePersonResponse>("api/v1/persons/1/with-response",
                                                                  expectedHttpStatusCode: HttpStatusCode.OK);
        }
    }
}