using System.Collections.Generic;
using System.Collections.Immutable;
using System.Net;
using System.Threading.Tasks;
using Controllers.Api.Persons;

namespace Controllers.TUnit.Test.Api.Persons.V1.Query
{
    /// <summary>
    /// Tests for QUERY /api/v1/persons endpoint using object-based expectedResponse.
    /// Uses the new AssertQueryAsync overloads that accept TResult expectedResponse instead of JSON strings.
    /// </summary>
    [Category("TUnit Controller")]
    [NotInParallel("PersonQueryTestsObjectResponse")]
    public partial class PersonQueryTestsObjectResponse : ApiTestBase
    {
        [Test]
        [Category("TUnit ObjectResponse")]
        [Category("TUnit QUERY")]
        public Task ObjectResponse_Should_Query_Persons()
        {
            var queryRequest = new
            {
                Name = "Son",
                MinAge = 50
            };

            var expectedPersons = new[]
                                  {
                                      new Person(Id: 1,
                                                 Name: "Son",
                                                 FirstName: "Goku",
                                                 Age: 99,
                                                 Emails: ImmutableList.Create(new Email("alf@gmx.de", "GMX"),
                                                                              new Email("abc@hotmail.de", "Microsoft")))
                                  };

            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons/search", queryRequest, expectedPersons);
        }

        [Test]
        [Category("TUnit ObjectResponse")]
        [Category("TUnit QUERY")]
        public Task ObjectResponse_Should_Query_Persons_With_Status_Code()
        {
            var queryRequest = new { Name = "Vegeta" };

            var expectedPersons = new[]
                                  {
                                      new Person(Id: 2,
                                                 Name: "Vegeta",
                                                 FirstName: "Unknown",
                                                 Age: 77,
                                                 Emails: ImmutableList.Create(new Email("abc@gmx.de", "GMX"),
                                                                              new Email("maxmustermann@hotmail.de", "Microsoft")))
                                  };

            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons/search",
                                                                queryRequest,
                                                                expectedPersons,
                                                                expectedHttpStatusCode: HttpStatusCode.OK);
        }

        [Test]
        [Category("TUnit ObjectResponse")]
        [Category("TUnit QUERY")]
        public Task ObjectResponse_Should_Query_Multiple_Persons()
        {
            var queryRequest = new { MinAge = 50 };

            var expectedPersons = new[]
                                  {
                                      new Person(Id: 1,
                                                 Name: "Son",
                                                 FirstName: "Goku",
                                                 Age: 99,
                                                 Emails: ImmutableList.Create(new Email("alf@gmx.de", "GMX"),
                                                                              new Email("abc@hotmail.de", "Microsoft"))),
                                      new Person(Id: 2,
                                                 Name: "Vegeta",
                                                 FirstName: "Unknown",
                                                 Age: 77,
                                                 Emails: ImmutableList.Create(new Email("abc@gmx.de", "GMX"),
                                                                              new Email("maxmustermann@hotmail.de", "Microsoft")))
                                  };

            return Client.AssertQueryAsync<IEnumerable<Person>>("api/v1/persons/search",
                                                                queryRequest,
                                                                expectedPersons);
        }
    }
}