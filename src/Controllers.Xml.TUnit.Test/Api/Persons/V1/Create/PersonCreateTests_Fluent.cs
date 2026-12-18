using System.Net;
using System.Threading.Tasks;
using Controllers.Xml.Api.Persons;
using Controllers.Xml.TUnit.Test.Api.Persons.V1.Shared;

namespace Controllers.Xml.TUnit.Test.Api.Persons.V1.Create
{
    /// <summary>
    /// Fluent API tests for POST /api/v1/persons endpoint (Endpoint-Stil: chain ends in ExecuteAsync).
    /// </summary>
    [NotInParallel("PersonCreateTests")]
    public partial class PersonCreateTests
    {
        [Test]
        [Category("TUnit Fluent")]
        [Category("TUnit POST")]
        public Task Fluent_Should_Create_Person_With_Object()
        {
            var person = TestHelpers.CreateValidPerson();

            return Client.AssertPost("api/v1/persons")
                         .Accepts(person)
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("CreatePerson.xml")
                         .ExecuteAsync();
        }

        [Test]
        [Category("TUnit Fluent")]
        [Category("TUnit POST")]
        public Task Fluent_Should_Create_Person_With_Json()
        {
            return Client.AssertPost("api/v1/persons")
                         .AcceptsFromEmbeddedJson("CreatePersonFull.xml")
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("CreatePersonFull.xml")
                         .ExecuteAsync();
        }

        [Test]
        [Category("TUnit Fluent")]
        [Category("TUnit POST")]
        public Task Fluent_Should_Create_Person_Ignore_Id()
        {
            var person = TestHelpers.CreateValidPerson();

            return Client.AssertPost("api/v1/persons")
                         .Accepts(person)
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("CreatePerson.xml")
                         .FilterDifferences(TestHelpers.IgnoreIdDifferences)
                         .ExecuteAsync();
        }

        [Test]
        [Category("TUnit Fluent")]
        [Category("TUnit Fluent.StatusCode")]
        [Category("TUnit POST")]
        public Task Fluent_Should_Create_Person_Without_Body_Comparison()
        {
            var person = TestHelpers.CreateValidPerson();

            // Body-less path: only status + typed result, no golden-file comparison (§15.6).
            return Client.AssertPost("api/v1/persons")
                         .Accepts(person)
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExecuteAsync();
        }
    }
}