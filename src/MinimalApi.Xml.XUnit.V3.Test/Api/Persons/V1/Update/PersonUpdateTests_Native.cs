using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using MinimalApi.Xml.XUnit.V3.Test.Api.Persons.V1.Shared;
using Xunit;

namespace MinimalApi.Xml.XUnit.V3.Test.Api.Persons.V1.Update
{
    /// <summary>
    /// Native API tests for PUT/PATCH /api/v1/persons endpoint.
    /// Uses the classic AssertPutAsync and AssertPatchAsync extension methods.
    /// </summary>
    [Trait("XUnit Minimal Api", "")]
    public partial class PersonUpdateTests : ApiTestBase
    {
        // ============================================================
        // NATIVE API TESTS - PATCH
        // ============================================================

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit PATCH", "")]
        public Task Native_Should_Patch_Person()
        {
            return Client.AssertPatchAsync<Person>("api/v1/persons",
                                                   "UpdatePerson.xml",
                                                   "UpdatePerson.xml");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit PATCH", "")]
        public Task Native_Should_Patch_Person_With_Status_Code()
        {
            return Client.AssertPatchAsync<Person>("api/v1/persons",
                                                   "UpdatePerson.xml",
                                                   "UpdatePerson.xml",
                                                   expectedHttpStatusCode: System.Net.HttpStatusCode.OK);
        }

        // ============================================================
        // NATIVE API TESTS - PUT
        // ============================================================

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit PUT", "")]
        public Task Native_Should_Put_Person()
        {
            return Client.AssertPutAsync<Person>("api/v1/persons",
                                                 "UpdatePerson.xml",
                                                 "UpdatePersonNew.xml");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit PUT", "")]
        public Task Native_Should_Put_Person_With_Status_Code()
        {
            return Client.AssertPutAsync<Person>("api/v1/persons",
                                                 "UpdatePerson.xml",
                                                 "UpdatePersonNew.xml",
                                                 expectedHttpStatusCode: System.Net.HttpStatusCode.OK);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit PUT", "")]
        public Task Native_Should_Put_Person_With_Inline_Json()
        {
            return Client.AssertPutAsync<Person?>("api/v1/persons",
                                                  /*lang=json,strict*/
                                                  "{\"Id\":1,\"Name\":\"Son\",\"FirstName\":\"Goku\",\"Age\":99,\"Emails\":[{\"EmailAddress\":\"alf@gmx.de\",\"Type\":\"GMX\"},{\"EmailAddress\":\"abc@hotmail.de\",\"Type\":\"Microsoft\"}]}",
                                                  /*lang=json,strict*/
                                                  "{\"id\":1,\"name\":\"Son\",\"firstName\":\"Goku\",\"age\":99,\"emails\":[{\"emailAddress\":\"alf@gmx.de\",\"type\":\"GMX\"},{\"emailAddress\":\"abc@hotmail.de\",\"type\":\"Microsoft\"}]}");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit PATCH", "")]
        public Task Native_Should_Patch_Person_Ignore_Id()
        {
            return Client.AssertPatchAsync<Person>("api/v1/persons",
                                                   "UpdatePerson.xml",
                                                   "UpdatePerson.xml",
                                                   differenceFunc: TestHelpers.IgnoreIdDifferences);
        }
    }
}