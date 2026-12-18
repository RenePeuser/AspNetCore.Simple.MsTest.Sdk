using System.Linq;
using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;

namespace MinimalApi.Xml.TUnit.Test.Probes.Status_200_Ok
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

            Assert.Expect.AreEqual("GokuPoc.xml, VegetaPoc.xml", string.Join(", ", cases),
                                 because: "Requests/ holds exactly GokuPoc.xml and VegetaPoc.xml - the Responses/ files of the same name must not become cases.",
                                 fix: "Check RequestCaseData.Dynamic: it strips the class name from the namespace, appends '.Requests' and yields one row per embedded .json (.xml for an XML api) there.");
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
        [StaticRequestLocator("MinimalApi.Xml.TUnit.Test.Probes.Status_200_Ok.Requests")]
        public Task Static_Locator_Should_Run_Every_Request_File(string useCase)
        {
            return ApiHostFixture.Client.AssertPostAsync<EchoRequestResponse>(EchoRequestUrl,
                                                                              useCase,
                                                                              useCase);
        }
    }
}