using System.Collections.Generic;
using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using MinimalApi.Xml.TUnit.Test.Api.Persons.V1.Shared;

namespace MinimalApi.Xml.TUnit.Test.Api.Persons.V1.Query
{
    [Category("TUnit MinimalApi")]
    public partial class PersonQueryTests : ApiTestBase
    {
        [Test]
        [Category("TUnit Native")]
        [Category("TUnit QUERY")]
        public Task Native_Should_Query_All_Persons()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>(url: "api/v1/persons",
                                                                expectedResult: "GetAllPersons.xml",
                                                                parameters: []);
        }

        [Test]
        [Category("TUnit Native")]
        [Category("TUnit QUERY")]
        public Task Native_Should_Query_All_Persons_With_Filtering()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons",
                                                                "GetAllPersons.xml",
                                                                TestHelpers.OrderByIdFilter);
        }

        [Test]
        [Category("TUnit Native")]
        [Category("TUnit QUERY")]
        public Task Native_Should_Query_All_Persons_Ignore_Id()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons",
                                                                "GetAllPersons.xml",
                                                                TestHelpers.IgnoreIdDifferences);
        }

        [Test]
        [Category("TUnit Native")]
        [Category("TUnit QUERY")]
        public Task Native_Should_Query_All_Persons_Ignore_Response()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons");
        }
    }
}