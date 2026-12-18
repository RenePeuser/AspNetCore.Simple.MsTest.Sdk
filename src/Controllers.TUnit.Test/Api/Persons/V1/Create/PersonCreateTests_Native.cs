using System.Threading.Tasks;
using Controllers.Api.Persons;
using Controllers.TUnit.Test.Api.Persons.V1.Shared;

namespace Controllers.TUnit.Test.Api.Persons.V1.Create
{
    /// <summary>
    /// Native API tests for POST /api/v1/persons endpoint.
    /// Uses the classic AssertPostAsync extension methods.
    /// </summary>
    [Category("TUnit Controller")]
    public partial class PersonCreateTests : ApiTestBase
    {
        // ============================================================
        // NATIVE API TESTS
        // ============================================================

        [Test]
        [Category("TUnit Native")]
        [Category("TUnit POST")]
        public Task Native_Should_Create_Person_With_Object()
        {
            var person = TestHelpers.CreateValidPerson();

            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  person,
                                                  "CreatePerson.json");
        }

        [Test]
        [Category("TUnit Native")]
        [Category("TUnit POST")]
        public Task Native_Should_Create_Person_With_Json_Files()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonFull.json",
                                                  "CreatePersonFull.json");
        }

        [Test]
        [Category("TUnit Native")]
        [Category("TUnit POST")]
        public Task Native_Should_Create_Person_With_Status_Code()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonFull.json",
                                                  "CreatePersonFull.json",
                                                  expectedHttpStatusCode: System.Net.HttpStatusCode.OK);
        }

        [Test]
        [Category("TUnit Native")]
        [Category("TUnit POST")]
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

        [Test]
        [Category("TUnit Native")]
        [Category("TUnit POST")]
        public Task Native_Should_Create_Person_Parameterized_Ignore_Id()
        {
            return Client.AssertPostAsync<Person>("api/v1/persons",
                                                  "CreatePersonParameterized.json",
                                                  "CreatePersonParameterized.json",
                                                  parameters: [("$Name$", "Son"), ("$Age$", 42)],
                                                  differenceFunc: TestHelpers.IgnoreIdDifferences);
        }
    }
}