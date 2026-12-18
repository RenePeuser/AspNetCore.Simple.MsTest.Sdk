using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Controllers.Xml.Api.Persons;
using Controllers.Xml.XUnit.V3.Test.Api.Persons.V1.Shared;
using Xunit;

namespace Controllers.Xml.XUnit.V3.Test.Api.Persons.V1.Query
{
    /// <summary>
    /// Fluent API tests for QUERY /api/v1/persons — the fluent twin of the native QUERY tests.
    /// </summary>
    public partial class PersonQueryTests
    {
        [Fact]
        [Trait("XUnit Fluent", "")]
        [Trait("XUnit QUERY", "")]
        public Task Fluent_Should_Query_All_Persons()
        {
            return Client.AssertQuery("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .ExecuteAsync();
        }

        [Fact]
        [Trait("XUnit Fluent", "")]
        [Trait("XUnit QUERY", "")]
        public Task Fluent_Should_Query_All_Persons_With_Filtering()
        {
            return Client.AssertQuery("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .FilterResponse(TestHelpers.OrderByIdFilter)
                         .ExecuteAsync();
        }

        [Fact]
        [Trait("XUnit Fluent", "")]
        [Trait("XUnit QUERY", "")]
        public Task Fluent_Should_Query_All_Persons_Ignore_Id()
        {
            return Client.AssertQuery("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .FilterDifferences(TestHelpers.IgnoreIdDifferences)
                         .ExecuteAsync();
        }

        [Fact]
        [Trait("XUnit Fluent", "")]
        [Trait("XUnit QUERY", "")]
        public Task Fluent_Should_Query_All_Persons_Without_Body_Comparison()
        {
            return Client.AssertQuery("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExecuteAsync();
        }
    }
}