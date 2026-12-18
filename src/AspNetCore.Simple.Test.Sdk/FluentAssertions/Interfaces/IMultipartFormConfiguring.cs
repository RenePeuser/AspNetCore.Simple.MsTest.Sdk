using System.IO;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// Builds a <c>multipart/form-data</c> request body - text fields, json parts and files, in the order given.
    /// Used inside <see cref="IHttpBodyRequestConfiguring.AcceptsMultipart"/>:
    /// <code>
    /// Client.AssertPost("api/v1/documents")
    ///       .AcceptsMultipart(form => form.WithField("description", "Contract")
    ///                                     .WithEmbeddedFile("file", "Contract.pdf"))
    ///       .Produces&lt;UploadResponse&gt;(HttpStatusCode.OK)
    ///       ...
    /// </code>
    /// </summary>
    public interface IMultipartFormConfiguring
    {
        /// <summary>A text field - what an HTML form input sends. A name may be used more than once.</summary>
        IMultipartFormConfiguring WithField(string name,
                                            string value);

        /// <summary>A part holding <paramref name="value"/> as json (application/json) - the usual "metadata" next to a file.</summary>
        IMultipartFormConfiguring WithJson<T>(string name,
                                              T value);

        /// <summary>A file part from bytes.</summary>
        /// <param name="name">The form field name the endpoint binds (IFormFile parameter / property name).</param>
        /// <param name="content">The file content.</param>
        /// <param name="fileName">The file name the request carries.</param>
        /// <param name="contentType">The part's content type - derived from the file extension when omitted.</param>
        IMultipartFormConfiguring WithFile(string name,
                                           byte[] content,
                                           string fileName,
                                           string? contentType = null);

        /// <summary>
        /// A file part from a stream. The stream is read completely right here, so the request can be sent (and
        /// re-sent by a retry) no matter what happens to the stream afterwards.
        /// </summary>
        IMultipartFormConfiguring WithFile(string name,
                                           Stream content,
                                           string fileName,
                                           string? contentType = null);

        /// <summary>
        /// A file part from a file embedded in the test assembly (EmbeddedResource) - the multipart counterpart of
        /// <c>AcceptsFromEmbeddedJson</c>. <paramref name="embeddedFileName"/> is the file name or its dotted path
        /// ("Uploads.Contract.pdf") and has to name exactly one resource.
        /// </summary>
        IMultipartFormConfiguring WithEmbeddedFile(string name,
                                                   string embeddedFileName,
                                                   string? contentType = null);
    }
}