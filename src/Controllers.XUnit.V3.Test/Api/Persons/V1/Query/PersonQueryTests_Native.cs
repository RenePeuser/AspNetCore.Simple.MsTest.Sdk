using System.Collections.Generic;
using System.Threading.Tasks;
using Controllers.Api.Persons;
using Controllers.XUnit.V3.Test.Api.Persons.V1.Shared;
using Xunit;

namespace Controllers.XUnit.V3.Test.Api.Persons.V1.Query
{
    [Trait("XUnit Controller", "")]
    public partial class PersonQueryTests : ApiTestBase
    {
        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit QUERY", "")]
        public Task Native_Should_Query_All_Persons()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>(url: "api/v1/persons",
                                                                expectedResult: "GetAllPersons.json",
                                                                parameters: []);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit QUERY", "")]
        public Task Native_Should_Query_All_Persons_With_Filtering()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons",
                                                                "GetAllPersons.json",
                                                                TestHelpers.OrderByIdFilter);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit QUERY", "")]
        public Task Native_Should_Query_All_Persons_Ignore_Id()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons",
                                                                "GetAllPersons.json",
                                                                TestHelpers.IgnoreIdDifferences);
        }

        [Fact]
        [Trait("XUnit Native", "")]
        [Trait("XUnit QUERY", "")]
        public Task Native_Should_Query_All_Persons_Ignore_Response()
        {
            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons");
        }
    }
}