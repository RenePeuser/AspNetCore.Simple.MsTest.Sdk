using System.Collections.Immutable;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using MinimalApi.Api.Persons.V1;
using MinimalApi.XUnit.V3.Test.Api.Persons.V1.Shared;
using Xunit;

namespace MinimalApi.XUnit.V3.Test.Api.Persons.V1.Get
{
    /// <summary>
    /// Tests for GET /api/v1/persons endpoint using object-based expectedResponse.
    /// Uses the new AssertGetAsync overloads that accept TResult expectedResponse instead of JSON strings.
    /// </summary>
    [Trait("XUnit Minimal Api", "")]
    public partial class PersonGetTestsObjectResponse : ApiTestBase
    {
        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit GET", "")]
        public Task ObjectResponse_Should_Get_Single_Person()
        {
            var expectedPerson = new Person(Id: 1,
                                            Name: "Son",
                                            FirstName: "Goku",
                                            Age: 99,
                                            Emails: ImmutableList.Create(new Email("alf@gmx.de", "GMX"),
                                                                         new Email("abc@hotmail.de", "Microsoft")));

            return Client.AssertGetAsync("api/v1/persons/1", expectedPerson);
        }

        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit GET", "")]
        public Task ObjectResponse_Should_Get_Person_With_Status_Code()
        {
            var expectedPerson = new Person(Id: 1,
                                            Name: "Son",
                                            FirstName: "Goku",
                                            Age: 99,
                                            Emails: ImmutableList.Create(new Email("alf@gmx.de", "GMX"),
                                                                         new Email("abc@hotmail.de", "Microsoft")));

            return Client.AssertGetAsync("api/v1/persons/1",
                                         expectedPerson,
                                         expectedHttpStatusCode: HttpStatusCode.OK);
        }

        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit GET", "")]
        public Task ObjectResponse_Should_Get_Person_With_Filter()
        {
            // Test uses differenceFunc instead of filterFunc to ignore emails differences
            var expectedPerson = new Person(Id: 999,
                                            Name: "Son",
                                            FirstName: "Goku",
                                            Age: 99,
                                            Emails: ImmutableList<Email>.Empty);

            return Client.AssertGetAsync("api/v1/persons/1",
                                         expectedPerson,
                                         differenceFunc: diffs => diffs.Where(d => !d.MemberPath.Contains("emails") && !d.MemberPath.Contains("id")));
        }

        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit GET", "")]
        public Task ObjectResponse_Should_Get_Person_Ignore_Id()
        {
            var expectedPerson = new Person(Id: 0,
                                            Name: "Son",
                                            FirstName: "Goku",
                                            Age: 99,
                                            Emails: ImmutableList.Create(new Email("alf@gmx.de", "GMX"),
                                                                         new Email("abc@hotmail.de", "Microsoft")));

            return Client.AssertGetAsync("api/v1/persons/1",
                                         expectedPerson,
                                         differenceFunc: TestHelpers.IgnoreIdDifferences);
        }
    }
}