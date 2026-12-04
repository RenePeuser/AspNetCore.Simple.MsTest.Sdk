using System.Threading.Tasks;
using Controllers.Api.Persons;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Controllers.Test.Api.Persons.V1.Update
{
    /// <summary>
    /// Native API tests for PUT/PATCH /api/v1/persons endpoint.
    /// Uses the classic AssertPutAsync and AssertPatchAsync extension methods.
    /// </summary>
    [TestClass]
    [TestCategory("MsTest Controller")]
    public partial class PersonUpdateTests : ApiTestBase
    {
        // ============================================================
        // NATIVE API TESTS - PATCH
        // ============================================================

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest PATCH")]
        public Task Native_Should_Patch_Person()
        {
            return Client.AssertPatchAsync<Person>("api/v1/persons",
                                                   "UpdatePerson.json",
                                                   "UpdatePerson.json");
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest PATCH")]
        public Task Native_Should_Patch_Person_With_Status_Code()
        {
            return Client.AssertPatchAsync<Person>("api/v1/persons",
                                                   "UpdatePerson.json",
                                                   "UpdatePerson.json",
                                                   expectedHttpStatusCode: System.Net.HttpStatusCode.OK);
        }

        // ============================================================
        // NATIVE API TESTS - PUT
        // ============================================================

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest PUT")]
        public Task Native_Should_Put_Person()
        {
            return Client.AssertPutAsync<Person>("api/v1/persons",
                                                 "UpdatePerson.json",
                                                 "UpdatePersonNew.json");
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest PUT")]
        public Task Native_Should_Put_Person_With_Status_Code()
        {
            return Client.AssertPutAsync<Person>("api/v1/persons",
                                                 "UpdatePerson.json",
                                                 "UpdatePersonNew.json",
                                                 expectedHttpStatusCode: System.Net.HttpStatusCode.OK);
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest PUT")]
        public Task Native_Should_Put_Person_With_Inline_Json()
        {
            return Client.AssertPutAsync<Person?>("api/v1/persons",
                                                  /*lang=json,strict*/
                                                  "{\"Id\":1,\"Name\":\"Son\",\"FirstName\":\"Goku\",\"Age\":99,\"Emails\":[{\"EmailAddress\":\"alf@gmx.de\",\"Type\":\"GMX\"},{\"EmailAddress\":\"abc@hotmail.de\",\"Type\":\"Microsoft\"}]}",
                                                  /*lang=json,strict*/
                                                  "{\"id\":1,\"name\":\"Son\",\"firstName\":\"Goku\",\"age\":99,\"emails\":[{\"emailAddress\":\"alf@gmx.de\",\"type\":\"GMX\"},{\"emailAddress\":\"abc@hotmail.de\",\"type\":\"Microsoft\"}]}");
        }
    }
}