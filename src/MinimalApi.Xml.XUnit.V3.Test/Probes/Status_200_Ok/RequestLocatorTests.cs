using System.Linq;
using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using Xunit;

namespace MinimalApi.Xml.XUnit.V3.Test.Probes.Status_200_Ok
{
    /// <summary>
    /// The request locator attributes of the sdk on xUnit: one theory row per embedded request file.
    /// </summary>
    public sealed class RequestLocatorTests
    {
        private const string EchoRequestUrl = "api/v1/persons/echo-request";

        [Fact]
        public async Task Locator_Should_Yield_One_Case_Per_Request_File()
        {
            var method = typeof(RequestLocatorTests).GetMethod(nameof(Dynamic_Locator_Should_Run_Every_Request_File))!;

            await using var tracker = new Xunit.Sdk.DisposalTracker();
            var rows = await new DynamicRequestLocatorAttribute().GetData(method, tracker);

            var cases = rows.Select(row => row.GetData().Single()?.ToString()).Order().ToArray();

            Assert.That.AreEqual("GokuPoc.xml, VegetaPoc.xml", string.Join(", ", cases),
                                 because: "Requests/ holds exactly GokuPoc.xml and VegetaPoc.xml - the Responses/ files of the same name must not become cases.",
                                 fix: "Check RequestCaseData.Dynamic: it strips the class name from the namespace, appends '.Requests' and yields one row per embedded .json (.xml for an XML api) there.");
        }

        [Theory]
        [DynamicRequestLocator]
        public Task Dynamic_Locator_Should_Run_Every_Request_File(string useCase)
        {
            return ApiHostFixture.Client.AssertPostAsync<EchoRequestResponse>(EchoRequestUrl,
                                                                              useCase,
                                                                              useCase);
        }

        [Theory]
        [StaticRequestLocator("MinimalApi.Xml.XUnit.V3.Test.Probes.Status_200_Ok.Requests")]
        public Task Static_Locator_Should_Run_Every_Request_File(string useCase)
        {
            return ApiHostFixture.Client.AssertPostAsync<EchoRequestResponse>(EchoRequestUrl,
                                                                              useCase,
                                                                              useCase);
        }
    }
}