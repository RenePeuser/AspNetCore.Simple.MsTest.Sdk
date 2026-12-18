using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinimalApi.Xml.Api.Persons.V1;
using MinimalApi.Xml.Test.Api.Persons.V1.Shared;

namespace MinimalApi.Xml.Test.Api.Persons.V1.Create
{
    /// <summary>
    /// Native API tests for POST /api/v1/persons endpoint.
    /// Uses the classic AssertPostAsync extension methods.
    /// </summary>
    [TestClass]
    [TestCategory("MsTest Minimal Api")]
    public partial class PersonCreateTests : ApiTestBase
    {
        // ============================================================
        // NATIVE API TESTS
        // ============================================================

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest POST")]
        public Task Native_Should_Create_Person_With_Object()
        {
            var person = TestHelpers.CreateValidPerson();

            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  person,
                                                  "CreatePerson.xml");
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest POST")]
        public Task Native_Should_Create_Person_With_Emails()
        {
            var person = TestHelpers.CreatePersonWithEmails();

            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  person,
                                                  "CreatePersonFull.xml");
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest POST")]
        public Task Native_Should_Create_Person_With_Json_Files()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonFull.xml",
                                                  "CreatePersonFull.xml");
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest POST")]
        public Task Native_Should_Create_Person_With_Status_Code()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonFull.xml",
                                                  "CreatePersonFull.xml",
                                                  expectedHttpStatusCode: System.Net.HttpStatusCode.Created);
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest POST")]
        public Task Native_Should_Create_Person_Parameterized()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonParameterized.xml",
                                                  "CreatePersonParameterized.xml",
                                                  [
                                                      ("$Name$", "Son"),
                                                      ("$Age$", 42)
                                                  ]);
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest POST")]
        public Task Native_Should_Create_Person_Parameterized_Ignore_Id()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonParameterized.xml",
                                                  "CreatePersonParameterized.xml",
                                                  parameters: [("$Name$", "Son"), ("$Age$", 42)],
                                                  differenceFunc: TestHelpers.IgnoreIdDifferences);
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest POST")]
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