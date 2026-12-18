using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinimalApi.Xml.Api.Persons.V1;
using MinimalApi.Xml.Test.Api.Persons.V1.Shared;

namespace MinimalApi.Xml.Test.Api.Persons.V1.Query
{
    [TestClass]
    [TestCategory("MsTest MinimalApi")]
    public partial class PersonQueryTests : ApiTestBase
    {
        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest QUERY")]
        public Task Native_Should_Query_All_Persons()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>(url: "api/v1/persons",
                                                                expectedResult: "GetAllPersons.xml",
                                                                parameters: []);
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest QUERY")]
        public Task Native_Should_Query_All_Persons_With_Filtering()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons",
                                                                "GetAllPersons.xml",
                                                                TestHelpers.OrderByIdFilter);
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest QUERY")]
        public Task Native_Should_Query_All_Persons_Ignore_Id()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons",
                                                                "GetAllPersons.xml",
                                                                TestHelpers.IgnoreIdDifferences);
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest QUERY")]
        public Task Native_Should_Query_All_Persons_Ignore_Response()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons");
        }
    }
}