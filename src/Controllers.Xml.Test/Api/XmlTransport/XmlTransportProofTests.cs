using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AspNetCore.Simple.MsTest.Sdk;
using Controllers.Xml.Api.Persons;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Controllers.Xml.Test.Api.XmlTransport
{
    /// <summary>
    /// Proves that the green api suite of this project really talks XML. The suite is the json suite,
    /// unchanged - so a green run alone would also be what a silently json-speaking sdk produces. These
    /// tests close that gap: the api refuses json, and the sdk still has to pass and fail for the right reasons.
    /// </summary>
    [TestClass]
    public sealed class XmlTransportProofTests : ApiTestBase
    {
        private const string PersonXml = "<Person><Id>1</Id><Name>Son</Name><FirstName>Goku</FirstName><Age>42</Age><Emails /></Person>";

        [TestMethod]
        [TestCategory("MsTest XML")]
        public async Task Api_Refuses_A_Json_Body()
        {
            using var content = new StringContent("{\"id\":1,\"name\":\"Son\",\"firstName\":\"Goku\",\"age\":42,\"emails\":[]}", Encoding.UTF8, "application/json");
            using var response = await Client.PostAsync(new System.Uri("api/v1/persons", System.UriKind.Relative), content).ConfigureAwait(false);

            Assert.That.IsTrue(!response.IsSuccessStatusCode,
                               because: "The api has no json input formatter. If it accepted json, every green sdk test of this project could just as well have sent json and would prove nothing about XML.",
                               fix: "Check Controllers.Xml.Startup: the SystemTextJsonInputFormatter has to be removed.");
        }

        [TestMethod]
        [TestCategory("MsTest XML")]
        public async Task Api_Answers_With_Xml()
        {
            using var response = await Client.GetAsync(new System.Uri("api/v1/persons/1", System.UriKind.Relative)).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            Assert.That.Contains(response.Content.Headers.ContentType?.MediaType ?? string.Empty,
                                 "xml",
                                 because: "The snapshots of this project are the json suite's - only an XML response proves the sdk converted it.",
                                 fix: "Check Controllers.Xml.Startup: only the XML output formatter may be registered.");

            Assert.That.IsTrue(body.TrimStart().StartsWith('<'),
                               because: $"The body has to be XML, not json. Body: {body}",
                               fix: "Check Controllers.Xml.Startup: only the XML output formatter may be registered.");
        }

        [TestMethod]
        [TestCategory("MsTest XML")]
        public Task Accepts_Object_Is_Sent_As_Xml()
        {
            // The api refuses json (Api_Refuses_A_Json_Body), so green here means the sdk sent XML
            var person = new Person(1, "Son", "Goku", 42, []);

            return Client.AssertPost("api/v1/persons")
                         .Accepts(person)
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExpectedResponse(person)
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest XML")]
        public Task Raw_Xml_Payload_Is_Sent_As_It_Is()
        {
            return Client.AssertPost("api/v1/persons")
                         .AcceptsFromXmlString(PersonXml)
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExpectedResponse(new Person(1, "Son", "Goku", 42, []))
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest XML")]
        public async Task Wrong_Value_In_Xml_Body_Must_Fail()
        {
            var exception = await Assert.That.ThrowsExactlyAsync<AssertFailedException>(() => Client.AssertGet("api/v1/persons/1")
                                                                                                    .Produces<Person>(HttpStatusCode.OK)
                                                                                                    .ExpectedResponse(new Person(1, "Son", "Goku", 98, []) with
                                                                                                    {
                                                                                                        Emails = [new Email("alf@gmx.de", "GMX"), new Email("abc@hotmail.de", "Microsoft")]
                                                                                                    })
                                                                                                    .ExecuteAsync(),
                                                                                        because: "The api answers age 99 as <Age>99</Age>. Converting the XML must keep the value - a conversion that drops or nulls it would compare nothing and go green.",
                                                                                        fix: "Check XmlToJsonConverter: a modelled element has to end up under its json name with its value.")
                                            .ConfigureAwait(false);

            Assert.That.Contains(exception.Message,
                                 "99",
                                 because: "The difference has to show the value the api wrote in its XML body.",
                                 fix: "Check that the converted body, not an empty one, reaches the diff.");
        }

        // The unmodelled-element case (lean endpoint, <Emails> on the wire only) is FilterFunc\OrderFuncTests,
        // ported unchanged from the json suite.
    }
}