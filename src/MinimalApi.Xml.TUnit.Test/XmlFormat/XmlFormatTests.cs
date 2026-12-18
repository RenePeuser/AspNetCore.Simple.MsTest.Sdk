using System;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using TUnit.Assertions.Exceptions;

namespace MinimalApi.Xml.TUnit.Test.XmlFormat
{
    /// <summary>
    /// A body and the file that stands for it speak the same format: an XML api is tested with *.xml payloads and
    /// *.xml snapshots, never with *.json. The snapshot of an XML response holds the XML the api writes - the body only.
    /// </summary>
    [Category("TUnit Minimal Api")]
    [Category("TUnit XmlFormat")]
    [NotInParallel("XmlFormatTests")]
    public sealed class XmlFormatTests : ApiTestBase
    {
        private static string SourceDirectory([CallerFilePath] string callerFilePath = "")
        {
            return Path.GetDirectoryName(callerFilePath)!;
        }

        [Test]
        public async Task Json_Snapshot_For_An_Xml_Response_Is_Refused_After_The_Call()
        {
            var exception = await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGet("api/v1/persons/1")
                                                                                                    .Produces<Person>(HttpStatusCode.OK)
                                                                                                    .ExpectedResponseFromEmbeddedJson("WrongFormat.json")
                                                                                                    .ExecuteAsync(),
                                                                                        because: "The api answers XML. Comparing it with a json file would pass or fail by accident of the conversion.",
                                                                                        fix: "Check ContentTypeHeaderValidationStep: a snapshot format that is not the response format fails.")
                                            .ConfigureAwait(false);

            Assert.Expect.Contains(exception.Message,
                                 "Use a *.xml snapshot",
                                 because: "The api answers XML, so the message has to say which file fits.",
                                 fix: "Check ContentTypeMismatchOutputStrategy.");
        }

        [Test]
        public async Task Json_Payload_For_An_Endpoint_That_Reads_Xml_Is_Refused_Before_The_Call()
        {
            var exception = await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertPost("api/v1/persons")
                                                                                                    .AcceptsFromEmbeddedJson("WrongFormat.json")
                                                                                                    .Produces<Person>(HttpStatusCode.OK)
                                                                                                    .ExecuteAsync(),
                                                                                        because: "The endpoint reads XML only. A *.json payload file is not what it is tested with.",
                                                                                        fix: "Check EndpointValidator.ValidatePayloadFormat.")
                                            .ConfigureAwait(false);

            Assert.Expect.Contains(exception.Message,
                                 "PAYLOAD FORMAT MISMATCH",
                                 because: "The failure has to say it is the payload file whose format is wrong.",
                                 fix: "Check EndpointValidationOutputBuilder.BuildContentFormatMismatch.");
        }

        [Test]
        public async Task Snapshot_That_Is_Not_Well_Formed_Xml_Says_So()
        {
            var exception = await Assert.Expect.ThrowsAsync<Exception>(() => Client.AssertGet("api/v1/persons/1")
                                                                                 .Produces<Person>(HttpStatusCode.OK)
                                                                                 .ExpectedResponseFromEmbeddedJson("BrokenSnapshot.xml")
                                                                                 .ExecuteAsync(),
                                                                     because: "A snapshot that is no XML must be reported as that, not as a difference.",
                                                                     fix: "Check SnapshotReferenceGuard.EnsureParseable.")
                                            .ConfigureAwait(false);

            Assert.Expect.Contains(exception.Message,
                                 "NOT WELL-FORMED XML",
                                 because: "The reason has to name the XML parse problem.",
                                 fix: "Check SnapshotReferenceGuard.EnsureWellFormedXml.");
        }

        [Test]
        public async Task Write_Response_Records_The_Xml_Body_Only()
        {
            var recorded = Path.Combine(SourceDirectory(), "Responses", "RecordedPerson.xml");

            File.Delete(recorded);

            try
            {
                // The new snapshot is recorded by the first call; the last call proves it describes the response.
                await Client.AssertGetAsync<Person>("api/v1/persons/1", "RecordedPerson.xml", writeResponse: true).ConfigureAwait(false);

                Assert.Expect.IsTrue(File.Exists(recorded),
                                   because: "Write response has to create the *.xml file - the json writers only know *.json, so without the XML writer nothing is written.",
                                   fix: "Check JsonComparisonStep.RecordXmlSnapshot and XmlSnapshotWriter.");

                var content = await File.ReadAllTextAsync(recorded).ConfigureAwait(false);

                Assert.Expect.Contains(content,
                                     "<Name>Son</Name>",
                                     because: "The file holds the XML the api wrote.",
                                     fix: "Check XmlSnapshotWriter.Write.");

                Assert.Expect.DoesNotContain(content,
                                           "statusCode",
                                           because: "An *.xml snapshot is the body only - no json envelope.",
                                           fix: "Check XmlSnapshotWriter.Write.");

                Assert.Expect.DoesNotContain(content,
                                           "xmlns:xsi",
                                           because: "The namespace declarations XmlSerializer adds to every root say nothing and are not recorded.",
                                           fix: "Check XmlSnapshotWriter.StripUnusedNamespaceDeclarations.");

                await Client.AssertGetAsync<Person>("api/v1/persons/1", "RecordedPerson.xml").ConfigureAwait(false);
            }
            finally
            {
                File.Delete(recorded);
            }
        }
    }
}