using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinimalApi.Xml.Api.Persons.V1;
using MinimalApi.Xml.Test.Api.Persons.V1.Shared;

namespace MinimalApi.Xml.Test.Api.Persons.V1.Get
{
    /// <summary>
    /// Fluent API tests for GET /api/v1/persons endpoint (Endpoint-Stil: chain ends in ExecuteAsync).
    /// </summary>
    public partial class PersonGetTests
    {
        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest GET")]
        public Task Fluent_Should_Get_All_Persons()
        {
            return Client.AssertGet("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest GET")]
        public Task Fluent_Should_Get_All_Persons_With_Filtering()
        {
            return Client.AssertGet("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .FilterResponse(TestHelpers.OrderByIdFilter)
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest GET")]
        public Task Fluent_Should_Get_All_Persons_Ignore_Id()
        {
            return Client.AssertGet("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .FilterDifferences(TestHelpers.IgnoreIdDifferences)
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest GET")]
        public Task Fluent_Should_Get_All_Persons_With_Type_Safe_Property_Ignore()
        {
            return Client.AssertGet("api/v1/persons")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetAllPersons.xml")
                         .IgnoreProperty(persons => persons.Select(p => p.Id))
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest GET")]
        public Task Fluent_Should_Get_Persons_By_Query_Parameter()
        {
            return Client.AssertGet("api/v1/persons?name=Son")
                         .Produces<IEnumerable<Person>>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("GetPersonByQuery.xml")
                         .ExecuteAsync();
        }
    }
}