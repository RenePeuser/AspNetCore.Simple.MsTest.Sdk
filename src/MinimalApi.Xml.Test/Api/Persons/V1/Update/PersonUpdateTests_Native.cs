using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinimalApi.Xml.Api.Persons.V1;
using MinimalApi.Xml.Test.Api.Persons.V1.Shared;

namespace MinimalApi.Xml.Test.Api.Persons.V1.Update
{
    /// <summary>
    /// Native API tests for PUT/PATCH /api/v1/persons endpoint.
    /// Uses the classic AssertPutAsync and AssertPatchAsync extension methods.
    /// </summary>
    [TestClass]
    [TestCategory("MsTest Minimal Api")]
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
                                                   "UpdatePerson.xml",
                                                   "UpdatePerson.xml");
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest PATCH")]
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

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest PUT")]
        public Task Native_Should_Put_Person()
        {
            return Client.AssertPutAsync<Person>("api/v1/persons",
                                                 "UpdatePerson.xml",
                                                 "UpdatePersonNew.xml");
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest PUT")]
        public Task Native_Should_Put_Person_With_Status_Code()
        {
            return Client.AssertPutAsync<Person>("api/v1/persons",
                                                 "UpdatePerson.xml",
                                                 "UpdatePersonNew.xml",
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

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest PATCH")]
        public Task Native_Should_Patch_Person_Ignore_Id()
        {
            return Client.AssertPatchAsync<Person>("api/v1/persons",
                                                   "UpdatePerson.xml",
                                                   "UpdatePerson.xml",
                                                   differenceFunc: TestHelpers.IgnoreIdDifferences);
        }
    }
}