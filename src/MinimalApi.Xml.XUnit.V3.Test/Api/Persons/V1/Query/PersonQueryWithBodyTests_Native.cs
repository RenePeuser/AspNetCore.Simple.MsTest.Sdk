using System.Collections.Generic;
using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using Xunit;

namespace MinimalApi.Xml.XUnit.V3.Test.Api.Persons.V1.Query
{
    [Trait("XUnit MinimalApi", "")]
    public partial class PersonQueryWithBodyTests : ApiTestBase
    {
        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit QUERY", "")]
        public Task Native_Should_Query_Person_With_Body_Full_Search()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons/search",
                                                                "QuerySearchRequest.xml",
                                                                "GetAllPersons.xml");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit QUERY", "")]
        public Task Native_Should_Query_Person_With_Body_Name_Filter()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons/search",
                                                                "QuerySearchRequestNameOnly.xml",
                                                                "GetPersonByQuery.xml");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit QUERY", "")]
        public Task Native_Should_Query_Person_With_Body_Age_Filter()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons/search",
                                                                "QuerySearchRequestAgeFilter.xml",
                                                                "GetPersonByQuery.xml");
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit QUERY", "")]
        public Task Native_Should_Query_Person_With_Body_Parameterized()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons/search",
                                                                "QuerySearchRequestParameterized.xml",
                                                                "GetPersonByQuery.xml",
                                                                [
                                                                    ("$Name$", "Son"),
                                                                    ("$MinAge$", 50)
                                                                ]);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit QUERY", "")]
        public Task Native_Should_Query_Person_With_Body_Ignore_Response()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>(url: "api/v1/persons/search",
                                                                payloadAsJson: "QuerySearchRequest.xml",
                                                                writeResponse: false);
        }
    }
}