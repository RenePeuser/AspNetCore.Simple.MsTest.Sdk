using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Controllers.Api.Documents
{
    public sealed record DocumentMetadata(string Category,
                                          IReadOnlyList<string> Tags);

    public sealed record UploadedFile(string FieldName,
                                      string FileName,
                                      string ContentType,
                                      long Length,
                                      string Sha256);

    public sealed record DocumentUploadResponse(string? Description,
                                                DocumentMetadata? Metadata,
                                                IReadOnlyList<UploadedFile> Files);

    /// <summary>
    /// multipart/form-data endpoints: what arrived (fields, json part, files with length and sha256) comes back,
    /// so a test sees whether the sdk sent the form it was told to send.
    /// </summary>
    [AllowAnonymous]
    [ApiVersion("1.0")]
    [Route("v{version:apiversion}/documents")]
    public class DocumentsController : ControllerBase
    {
        [HttpPost]
        [Consumes("multipart/form-data")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(DocumentUploadResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public IActionResult Upload(IFormFile? file,
                                    [FromForm] string? description,
                                    [FromForm] string? metadata)
        {
            if (file is null)
            {
                return Problem(title: "The form has no file.", detail: "Send the document as the form field 'file'.", statusCode: StatusCodes.Status400BadRequest);
            }

            return Ok(new DocumentUploadResponse(description, ReadMetadata(metadata), [Describe(file)]));
        }

        [HttpPost("batch")]
        [Consumes("multipart/form-data")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(DocumentUploadResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public IActionResult UploadBatch(IEnumerable<IFormFile>? files,
                                         [FromForm] string? description)
        {
            var uploaded = (files ?? []).Select(Describe).ToList();

            if (uploaded.Count == 0)
            {
                return Problem(title: "The form has no files.", detail: "Send the documents as the form field 'files'.", statusCode: StatusCodes.Status400BadRequest);
            }

            return Ok(new DocumentUploadResponse(description, null, uploaded));
        }

        private static DocumentMetadata? ReadMetadata(string? metadata)
        {
            return string.IsNullOrWhiteSpace(metadata) ? null : JsonSerializer.Deserialize<DocumentMetadata>(metadata, JsonSerializerOptions.Web);
        }

        private static UploadedFile Describe(IFormFile file)
        {
            using var stream = file.OpenReadStream();

            var sha256 = Convert.ToHexStringLower(SHA256.HashData(stream));

            return new UploadedFile(file.Name, file.FileName, file.ContentType, file.Length, sha256);
        }
    }
}