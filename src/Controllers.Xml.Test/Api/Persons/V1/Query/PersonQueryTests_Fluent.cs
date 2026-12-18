using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Controllers.Xml.Api.Persons;
using Controllers.Xml.Test.Api.Persons.V1.Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Controllers.Xml.Test.Api.Persons.V1.Query
{
    /// <summary>
    /// Fluent API tests for QUERY /api/v1/persons — the fluent twin of the native QUERY tests.
    /// </summary>
    public partial class PersonQueryTests
    {
        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest QUERY")]
        public Task Fluent_Should_Query_All_Persons()
        {
            return Client.AssertQuery("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest QUERY")]
        public Task Fluent_Should_Query_All_Persons_With_Filtering()
        {
            return Client.AssertQuery("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .FilterResponse(TestHelpers.OrderByIdFilter)
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest QUERY")]
        public Task Fluent_Should_Query_All_Persons_Ignore_Id()
        {
            return Client.AssertQuery("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .FilterDifferences(TestHelpers.IgnoreIdDifferences)
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest QUERY")]
        public Task Fluent_Should_Query_All_Persons_Without_Body_Comparison()
        {
            return Client.AssertQuery("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExecuteAsync();
        }
    }
}