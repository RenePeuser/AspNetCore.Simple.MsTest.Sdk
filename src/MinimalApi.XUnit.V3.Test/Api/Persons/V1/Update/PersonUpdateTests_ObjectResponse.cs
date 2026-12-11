using System.Collections.Immutable;
using System.Threading.Tasks;
using MinimalApi.Api.Persons.V1;
using Xunit;

namespace MinimalApi.XUnit.V3.Test.Api.Persons.V1.Update
{
    /// <summary>
    /// Tests for PUT/PATCH /api/v1/persons endpoint using object-based expectedResponse.
    /// Uses the new AssertPutAsync/AssertPatchAsync overloads that accept TResult expectedResponse instead of JSON strings.
    /// </summary>
    [Trait("XUnit Minimal Api", "")]
    public partial class PersonUpdateTestsObjectResponse : ApiTestBase
    {
        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit PUT", "")]
        public Task ObjectResponse_Should_Update_Person_With_Put()
        {
            var personToUpdate = new Person(Id: 1,
                                            Name: "Son",
                                            FirstName: "Goku Updated",
                                            Age: 100,
                                            Emails: ImmutableList<Email>.Empty);

            var expectedPerson = new Person(Id: 1,
                                            Name: "Son",
                                            FirstName: "Goku Updated",
                                            Age: 100,
                                            Emails: ImmutableList<Email>.Empty);

            return Client.AssertPutAsync("api/v1/persons", personToUpdate, expectedPerson);
        }

        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit PUT", "")]
        public Task ObjectResponse_Should_Update_Person_With_Status_Code()
        {
            var personToUpdate = new Person(Id: 2,
                                            Name: "Vegeta",
                                            FirstName: "Prince",
                                            Age: 80,
                                            Emails: ImmutableList<Email>.Empty);

            var expectedPerson = new Person(Id: 2,
                                            Name: "Vegeta",
                                            FirstName: "Prince",
                                            Age: 80,
                                            Emails: ImmutableList<Email>.Empty);

            return Client.AssertPutAsync("api/v1/persons",
                                         personToUpdate,
                                         expectedPerson,
                                         expectedHttpStatusCode: System.Net.HttpStatusCode.OK);
        }
    }
}