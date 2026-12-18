using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using Xunit;

namespace MinimalApi.Xml.XUnit.V3.Test.Api.Persons.V1.Delete
{
    /// <summary>
    /// Tests for DELETE /api/v1/persons endpoint using object-based expectedResponse.
    /// Uses the new AssertDeleteAsync overloads that accept TResult expectedResponse instead of JSON strings.
    /// </summary>
    [Trait("XUnit Minimal Api", "")]
    public partial class PersonDeleteTestsObjectResponse : ApiTestBase
    {
        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit DELETE", "")]
        public Task ObjectResponse_Should_Delete_Person()
        {
            // DeletedAt timestamp is dynamic, so we don't include it in the assertion
            var expectedResponse = /*lang=json,strict*/ """
                                                        {
                                                            "id": 1,
                                                            "name": "Son",
                                                            "firstName": "Goku",
                                                            "deleted": true
                                                        }
                                                        """;

            return Client.AssertDeleteAsync<DeletePersonResponse>("api/v1/persons/1/with-response",
                                                                  expectedResponse);
        }

        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit DELETE", "")]
        public Task ObjectResponse_Should_Delete_Person_With_Status_Code()
        {
            // DeletedAt timestamp is dynamic, so we don't include it in the assertion
            var expectedResponse = /*lang=json,strict*/ """
                                                        {
                                                            "id": 1,
                                                            "name": "Son",
                                                            "firstName": "Goku",
                                                            "deleted": true
                                                        }
                                                        """;

            return Client.AssertDeleteAsync<DeletePersonResponse>("api/v1/persons/1/with-response",
                                                                  expectedResponse,
                                                                  skipEndpointValidation: false);
        }
    }
}