using System.Linq;
using System.Threading.Tasks;
using MinimalApi.Api.Persons.V1;

namespace MinimalApi.TUnit.Test.Probes.Status_200_Ok
{
    /// <summary>
    /// The request locator attributes of the sdk on xUnit: one theory row per embedded request file.
    /// </summary>
    public sealed class RequestLocatorTests
    {
        private const string EchoRequestUrl = "api/v1/persons/echo-request";

        [Test]
        public void Locator_Should_Yield_One_Case_Per_Request_File()
        {
            var method = typeof(RequestLocatorTests).GetMethod(nameof(Dynamic_Locator_Should_Run_Every_Request_File))!;
            var rows = new DynamicRequestLocatorAttribute().GetRows(method);

            var cases = rows.Select(row => row.Single()?.ToString()).Order().ToArray();

            Assert.Expect.AreEqual("GokuPoc.json, VegetaPoc.json", string.Join(", ", cases),
                                 because: "Requests/ holds exactly GokuPoc.json and VegetaPoc.json - the Responses/ files of the same name must not become cases.",
                                 fix: "Check RequestCaseData.Dynamic: it strips the class name from the namespace, appends '.Requests' and yields one row per embedded .json there.");
        }

        [Test]
        [DynamicRequestLocator]
        public Task Dynamic_Locator_Should_Run_Every_Request_File(string useCase)
        {
            return ApiHostFixture.Client.AssertPostAsync<EchoRequestResponse>(EchoRequestUrl,
                                                                              useCase,
                                                                              useCase);
        }

        [Test]
        [StaticRequestLocator("MinimalApi.TUnit.Test.Probes.Status_200_Ok.Requests")]
        public Task Static_Locator_Should_Run_Every_Request_File(string useCase)
        {
            return ApiHostFixture.Client.AssertPostAsync<EchoRequestResponse>(EchoRequestUrl,
                                                                              useCase,
                                                                              useCase);
        }
    }
}