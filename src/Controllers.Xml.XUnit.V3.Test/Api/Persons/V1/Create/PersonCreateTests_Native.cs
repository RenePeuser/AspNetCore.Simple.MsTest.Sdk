using System.Threading.Tasks;
using Controllers.Xml.Api.Persons;
using Controllers.Xml.XUnit.V3.Test.Api.Persons.V1.Shared;
using Xunit;

namespace Controllers.Xml.XUnit.V3.Test.Api.Persons.V1.Create
{
    /// <summary>
    /// Native API tests for POST /api/v1/persons endpoint.
    /// Uses the classic AssertPostAsync extension methods.
    /// </summary>
    [Trait("XUnit Controller", "")]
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
                                                  "CreatePerson.xml");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_With_Json_Files()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonFull.xml",
                                                  "CreatePersonFull.xml");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_With_Status_Code()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonFull.xml",
                                                  "CreatePersonFull.xml",
                                                  expectedHttpStatusCode: System.Net.HttpStatusCode.OK);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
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

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit POST", "")]
        public Task Native_Should_Create_Person_Parameterized_Ignore_Id()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonParameterized.xml",
                                                  "CreatePersonParameterized.xml",
                                                  parameters: [("$Name$", "Son"), ("$Age$", 42)],
                                                  differenceFunc: TestHelpers.IgnoreIdDifferences);
        }
    }
}