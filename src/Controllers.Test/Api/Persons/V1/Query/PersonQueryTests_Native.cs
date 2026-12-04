using System.Collections.Generic;
using System.Threading.Tasks;
using Controllers.Api.Persons;
using Controllers.Test.Api.Persons.V1.Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Controllers.Test.Api.Persons.V1.Query
{
    [TestClass]
    [TestCategory("MsTest Controller")]
    public partial class PersonQueryTests : ApiTestBase
    {
        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest QUERY")]
        public Task Native_Should_Query_All_Persons()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>(url: "api/v1/persons",
                                                                expectedResult: "GetAllPersons.json",
                                                                parameters: []);
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest QUERY")]
        public Task Native_Should_Query_All_Persons_With_Filtering()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons",
                                                                "GetAllPersons.json",
                                                                TestHelpers.OrderByIdFilter);
        }

        [TestMethod]
        [TestCategory("MsTest Native")]
        [TestCategory("MsTest QUERY")]
        public Task Native_Should_Query_All_Persons_Ignore_Id()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons",
                                                                "GetAllPersons.json",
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