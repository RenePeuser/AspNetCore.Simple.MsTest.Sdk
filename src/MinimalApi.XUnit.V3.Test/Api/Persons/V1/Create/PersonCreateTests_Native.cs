using System.Threading.Tasks;
using MinimalApi.Api.Persons.V1;
using MinimalApi.XUnit.V3.Test.Api.Persons.V1.Shared;
using Xunit;

namespace MinimalApi.XUnit.V3.Test.Api.Persons.V1.Create
{
    /// <summary>
    /// Native API tests for POST /api/v1/persons endpoint.
    /// Uses the classic AssertPostAsync extension methods.
    /// </summary>
    [Trait("XUnit Minimal Api", "")]
    public partial class PersonCreateTests : ApiTestBase
    {
        // ============================================================
        // NATIVE API TESTS
        // ============================================================

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_With_Object()
        {
            var person = TestHelpers.CreateValidPerson();

            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  person,
                                                  "CreatePerson.json");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_With_Emails()
        {
            var person = TestHelpers.CreatePersonWithEmails();

            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  person,
                                                  "CreatePersonFull.json");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_With_Json_Files()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonFull.json",
                                                  "CreatePersonFull.json");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_With_Status_Code()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonFull.json",
                                                  "CreatePersonFull.json",
                                                  expectedHttpStatusCode: System.Net.HttpStatusCode.Created);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_Parameterized()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonParameterized.json",
                                                  "CreatePersonParameterized.json",
                                                  [
                                                      ("$Name$", "Son"),
                                                      ("$Age$", 42)
                                                  ]);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_Parameterized_Ignore_Id()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonParameterized.json",
                                                  "CreatePersonParameterized.json",
                                                  parameters: [("$Name$", "Son"), ("$Age$", 42)],
                                                  differenceFunc: TestHelpers.IgnoreIdDifferences);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_With_Inline_Json()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  /*lang=json,strict*/
                                                  "{\"Id\":1,\"Name\":\"Son\",\"FirstName\":\"Goku\",\"Age\":99,\"Emails\":[{\"EmailAddress\":\"alf@gmx.de\",\"Type\":\"GMX\"},{\"EmailAddress\":\"abc@hotmail.de\",\"Type\":\"Microsoft\"}]}",
                                                  /*lang=json,strict*/
                                                  "{\"content\":{\"headers\":[{\"key\":\"Content-Type\",\"value\":[\"application/json; charset=utf-8\"]}],\"value\":{\"id\":1,\"name\":\"Son\",\"firstName\":\"Goku\",\"age\":99,\"emails\":[{\"emailAddress\":\"alf@gmx.de\",\"type\":\"GMX\"},{\"emailAddress\":\"abc@hotmail.de\",\"type\":\"Microsoft\"}]}},\"statusCode\":\"Created\",\"headers\":[],\"trailingHeaders\":[],\"isSuccessStatusCode\":true}");
        }
    }
}