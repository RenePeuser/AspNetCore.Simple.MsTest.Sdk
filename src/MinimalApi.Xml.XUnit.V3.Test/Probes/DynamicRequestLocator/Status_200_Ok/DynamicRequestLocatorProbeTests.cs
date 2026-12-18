using System.Linq;
using System.Net;
using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using Xunit;
using Xunit.Sdk;

namespace MinimalApi.Xml.XUnit.V3.Test.Probes.DynamicRequestLocator.Status_200_Ok
{
    public sealed class EchoRequestResponse2
    {
    }

    /// <summary>
    /// Probe G4 (NEXT_STEPS "Test gaps"): does <c>[DynamicRequestLocator]</c> still work as the root README advertises?
    /// The README passes ONE file name as payload AND expected response - the engine has to read it from
    /// <c>Requests/</c> for the body and from <c>Responses/</c> for the snapshot.
    ///
    /// <para>
    /// Request and response files differ on purpose: only the response carries <c>correlationId</c>. A green run
    /// therefore proves the snapshot came from <c>Responses/</c>, not from the request file of the same name.
    /// </para>
    /// </summary>
    [Trait("XUnit Minimal Api", "")]
    [Trait("XUnit Probe", "")]
    public sealed class DynamicRequestLocatorProbeTests : ApiTestBase
    {
        private const string EchoRequestUrl = "api/v1/persons/echo-request";

        private const string LocatorFix = "Check DynamicRequestLocatorAttribute.GetData: it strips the class name from the namespace, appends '.Requests' and yields one case per embedded .json there.";

        [Fact]
        public async Task Locator_Should_Yield_One_Case_Per_Request_File()
        {
            var method = typeof(DynamicRequestLocatorProbeTests).GetMethod(nameof(Classic_Chain_Should_Pass_For_Every_Request_File))!;

            await using var tracker = new DisposalTracker();
            var rows = await new DynamicRequestLocatorAttribute().GetData(method, tracker);

            var cases = rows.Select(row => row.GetData().Single()?.ToString())
                            .Order()
                            .ToArray();

            Assert.That.AreEqual("Goku.xml, Vegeta.xml", string.Join(", ", cases),
                                 because: "Requests/ holds exactly Goku.xml and Vegeta.xml - the Responses/ files of the same name must not become cases.",
                                 fix: LocatorFix);
        }

        [Theory]
        [DynamicRequestLocator]
        public Task Classic_Chain_Should_Pass_For_Every_Request_File(string useCase)
        {
            return Client.AssertPostAsync<EchoRequestResponse>(EchoRequestUrl,
                                                                useCase,
                                                                useCase);
        }


        [Theory]
        [DynamicRequestLocator]
        public Task Fluent_Chain_Should_Pass_For_Every_Request_File(string useCase)
        {
            return Client.AssertPost(EchoRequestUrl)
                         .AcceptsFromEmbeddedJson(useCase)
                         .Produces<EchoRequestResponse>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson(useCase)
                         .ExecuteAsync();
        }

        [Theory]
        [DynamicRequestLocator(HttpStatusCode.OK)]
        public Task Extra_Parameters_Should_Follow_The_File_Name(string useCase,
                                                                 HttpStatusCode statusCode)
        {
            return Client.AssertPost(EchoRequestUrl)
                         .AcceptsFromEmbeddedJson(useCase)
                         .Produces<EchoRequestResponse>(statusCode)
                         .ExpectedResponseFromEmbeddedJson(useCase)
                         .ExecuteAsync();
        }

        [Theory]
        [DynamicRequestLocator]
        public async Task Response_Of_The_Other_Case_Should_Fail(string useCase)
        {
            var otherCase = useCase == "Goku.xml" ? "Vegeta.xml" : "Goku.xml";

            await Assert.That.ThrowsExactlyAsync<XunitException>(() => Client.AssertPost(EchoRequestUrl)
                                                                                    .AcceptsFromEmbeddedJson(useCase)
                                                                                    .Produces<EchoRequestResponse>(HttpStatusCode.OK)
                                                                                    .ExpectedResponseFromEmbeddedJson(otherCase)
                                                                                    .ExecuteAsync(),
                                                                        because: "The request of one case against the snapshot of the other has to fail - otherwise the located files are not compared at all.",
                                                                        fix: LocatorFix).ConfigureAwait(false);
        }
    }
}