using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AspNetCore.Simple.MsTest.Sdk;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinimalApi.Api.Documents.V1;

namespace MinimalApi.Test.Api.Documents.V1
{
    /// <summary>
    /// multipart/form-data through the fluent chain (AcceptsMultipart). The api answers with what arrived - field
    /// values, the json part, and per file its name, content type, length and sha256 - so a green test proves the
    /// sdk sent exactly the form it was told to send.
    /// </summary>
    [TestClass]
    public sealed class DocumentUploadTests : ApiTestBase
    {
        private static readonly byte[] Hello = Encoding.UTF8.GetBytes("Hello multipart");

        private static string Sha256Of(byte[] content)
        {
            return Convert.ToHexStringLower(SHA256.HashData(content));
        }

        [TestMethod]
        [TestCategory("MsTest Multipart")]
        public Task File_Field_And_Json_Part_Arrive()
        {
            return Client.AssertPost("api/v1/documents")
                         .AcceptsMultipart(form => form.WithField("description", "Contract")
                                                       .WithJson("metadata", new DocumentMetadata("legal", ["signed", "2026"]))
                                                       .WithFile("file", Hello, "hello.txt"))
                         .Produces<DocumentUploadResponse>(HttpStatusCode.OK)
                         .ExpectedResponse(new DocumentUploadResponse("Contract",
                                                                      new DocumentMetadata("legal", ["signed", "2026"]),
                                                                      [new UploadedFile("file", "hello.txt", "text/plain", Hello.Length, Sha256Of(Hello))]))
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Multipart")]
        public Task Stream_File_With_Explicit_Content_Type_Arrives()
        {
            using var stream = new MemoryStream(Hello);

            return Client.AssertPost("api/v1/documents")
                         .AcceptsMultipart(form => form.WithFile("file", stream, "hello.bin", "application/x-custom"))
                         .Produces<DocumentUploadResponse>(HttpStatusCode.OK)
                         .ExpectedResponse(new DocumentUploadResponse(null,
                                                                      null,
                                                                      [new UploadedFile("file", "hello.bin", "application/x-custom", Hello.Length, Sha256Of(Hello))]))
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Multipart")]
        public async Task Embedded_File_Arrives()
        {
            var response = await Client.AssertPost("api/v1/documents")
                                       .AcceptsMultipart(form => form.WithEmbeddedFile("file", "MultipartContract.txt"))
                                       .Produces<DocumentUploadResponse>(HttpStatusCode.OK)
                                       .ExecuteAsync()
                                       .ConfigureAwait(false);

            var file = response.Files[0];

            Assert.That.AreEqual("MultipartContract.txt",
                                 file.FileName,
                                 because: "The embedded file has to be sent under its own file name, not under its manifest resource name.",
                                 fix: "Check MultipartFormBuilder.WithEmbeddedFile: the file name is the last two dot segments.");

            Assert.That.AreEqual("text/plain",
                                 file.ContentType,
                                 because: "Without an explicit content type the extension decides it.",
                                 fix: "Check MultipartForm.ContentTypeFor.");

            Assert.That.IsTrue(file.Length > 0,
                               because: "The embedded file is not empty - an empty upload means the resource was not read.",
                               fix: "Check MultipartFormBuilder.WithEmbeddedFile.");
        }

        [TestMethod]
        [TestCategory("MsTest Multipart")]
        public Task Several_Files_Under_One_Name_Arrive_In_Order()
        {
            var second = Encoding.UTF8.GetBytes("Second file");

            return Client.AssertPost("api/v1/documents/batch")
                         .AcceptsMultipart(form => form.WithField("description", "Batch")
                                                       .WithFile("files", Hello, "first.txt")
                                                       .WithFile("files", second, "second.json"))
                         .Produces<DocumentUploadResponse>(HttpStatusCode.OK)
                         .ExpectedResponse(new DocumentUploadResponse("Batch",
                                                                      null,
                                                                      [
                                                                          new UploadedFile("files", "first.txt", "text/plain", Hello.Length, Sha256Of(Hello)),
                                                                          new UploadedFile("files", "second.json", "application/json", second.Length, Sha256Of(second))
                                                                      ]))
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Multipart")]
        public Task Form_Without_File_Answers_Bad_Request()
        {
            return Client.AssertPost("api/v1/documents")
                         .AcceptsMultipart(form => form.WithField("description", "no file"))
                         .Produces(HttpStatusCode.BadRequest)
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Multipart")]
        public async Task Wrong_Hash_Must_Fail_And_Show_The_Form_As_Curl()
        {
            var exception = await Assert.That.ThrowsExactlyAsync<AssertFailedException>(() => Client.AssertPost("api/v1/documents")
                                                                                                    .AcceptsMultipart(form => form.WithField("description", "Contract")
                                                                                                                                  .WithFile("file", Hello, "hello.txt"))
                                                                                                    .Produces<DocumentUploadResponse>(HttpStatusCode.OK)
                                                                                                    .ExpectedResponse(new DocumentUploadResponse("Contract",
                                                                                                                                                 null,
                                                                                                                                                 [new UploadedFile("file", "hello.txt", "text/plain", Hello.Length, "not-the-hash")]))
                                                                                                    .ExecuteAsync(),
                                                                                        because: "The api hashes the bytes that arrived. A wrong expected hash has to fail - a green run would mean the comparison never saw the file part.",
                                                                                        fix: "Check MultipartForm.ToHttpContent and the response comparison.")
                                            .ConfigureAwait(false);

            Assert.That.Contains(exception.Message,
                                 Sha256Of(Hello),
                                 because: "The difference has to show the hash of the bytes the sdk really sent.",
                                 fix: "Check that the multipart body reaches the api unchanged.");

            Assert.That.Contains(exception.Message,
                                 "--form 'file=@hello.txt;type=text/plain'",
                                 because: "The curl of a multipart call has to show the form, so the call can be replayed - a json --data-raw would send something else.",
                                 fix: "Check CurlBuilder: a request with SentMultipartForm prints --form arguments.");

            Assert.That.Contains(exception.Message,
                                 "--form 'description=Contract'",
                                 because: "Text fields belong into the curl, too.",
                                 fix: "Check MultipartForm.ToCurlArguments.");
        }

        [TestMethod]
        [TestCategory("MsTest Multipart")]
        public async Task Validation_Failure_Names_The_Form_Parts_As_Request()
        {
            var exception = await Assert.That.ThrowsExactlyAsync<AssertFailedException>(() => Client.AssertPost("api/v1/documents")
                                                                                                    .AcceptsMultipart(form => form.WithField("description", "Contract")
                                                                                                                                  .WithFile("file", Hello, "hello.txt"))
                                                                                                    .Produces<DocumentMetadata>(HttpStatusCode.OK)
                                                                                                    .ExecuteAsync(),
                                                                                        because: "The api answers a DocumentUploadResponse - declaring another type fails the endpoint validation before the call.",
                                                                                        fix: "Check the endpoint validation of the response type.")
                                            .ConfigureAwait(false);

            Assert.That.Contains(exception.Message,
                                 "Request    : description: Contract; file: file 'hello.txt' (text/plain, 15 bytes)",
                                 because: "The HTTP section names the request body. For a form that is its parts - an empty line would hide what was sent.",
                                 fix: "Check EndpointValidationOutputBuilder.GetRequestBody: a context with a MultipartForm prints MultipartForm.Describe().");
        }

        [TestMethod]
        [TestCategory("MsTest Multipart")]
        public void Empty_Form_Is_Refused()
        {
            Assert.That.ThrowsExactly<ArgumentException>(() => Client.AssertPost("api/v1/documents")
                                                                     .AcceptsMultipart(_ => { }),
                                                         because: "An empty form is no body - the line would read as if it sent one.",
                                                         fix: "Check MultipartFormBuilder.Build.");
        }

        [TestMethod]
        [TestCategory("MsTest Multipart")]
        public void Unknown_Embedded_File_Is_Refused()
        {
            var exception = Assert.That.ThrowsExactly<ArgumentException>(() => Client.AssertPost("api/v1/documents")
                                                                                     .AcceptsMultipart(form => form.WithEmbeddedFile("file", "DoesNotExist.pdf")),
                                                                         because: "A missing embedded file must not be sent as an empty upload.",
                                                                         fix: "Check MultipartFormBuilder.FindResource.");

            Assert.That.Contains(exception.Message,
                                 "EmbeddedResource",
                                 because: "The message has to say how to embed the file.",
                                 fix: "Check MultipartFormBuilder.FindResource.");
        }
    }
}