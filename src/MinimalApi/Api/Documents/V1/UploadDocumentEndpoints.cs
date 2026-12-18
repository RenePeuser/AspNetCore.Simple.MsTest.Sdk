using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using Extensions.Pack;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Endpoints;

namespace MinimalApi.Api.Documents.V1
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

    public static class AddUploadDocumentEndpointsExtension
    {
        public static void AddUploadDocumentEndpoints(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<IEndpoint, UploadDocumentEndpoints>();
        }
    }

    /// <summary>
    /// multipart/form-data endpoints: what arrived (fields, json part, files with length and sha256) comes back,
    /// so a test sees whether the sdk sent the form it was told to send.
    /// </summary>
    internal sealed class UploadDocumentEndpoints : IEndpoint
    {
        public void Map(IEndpointRouteBuilder routeBuilder)
        {
            // No antiforgery middleware in this api - form endpoints carry its metadata and would refuse to run
            routeBuilder.MapPost("documents", (IFormFile? file, [FromForm] string? description, [FromForm] string? metadata) =>
                                                  file is null
                                                      ? Results.Problem(title: "The form has no file.", detail: "Send the document as the form field 'file'.", statusCode: StatusCodes.Status400BadRequest)
                                                      : Results.Ok(new DocumentUploadResponse(description, ReadMetadata(metadata), [Describe(file)])))
                        .DisableAntiforgery()
                        .WithName("uploadDocumentV1")
                        .WithTags("Documents")
                        .Accepts<IFormFile>("multipart/form-data")
                        .Produces<DocumentUploadResponse>(StatusCodes.Status200OK)
                        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                        .MapToApiVersion(1);

            routeBuilder.MapPost("documents/batch", (IFormFileCollection files, [FromForm] string? description) =>
                                                        files.Count == 0
                                                            ? Results.Problem(title: "The form has no files.", detail: "Send the documents as the form field 'files'.", statusCode: StatusCodes.Status400BadRequest)
                                                            : Results.Ok(new DocumentUploadResponse(description, null, files.Select(Describe).ToList())))
                        .DisableAntiforgery()
                        .WithName("uploadDocumentsV1")
                        .WithTags("Documents")
                        .Accepts<IFormFileCollection>("multipart/form-data")
                        .Produces<DocumentUploadResponse>(StatusCodes.Status200OK)
                        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                        .MapToApiVersion(1);
        }

        private static DocumentMetadata? ReadMetadata(string? metadata)
        {
            return string.IsNullOrWhiteSpace(metadata) ? null : JsonSerializer.Deserialize<DocumentMetadata>(metadata, JsonSerializerOptions.Web);
        }

        private static UploadedFile Describe(IFormFile file)
        {
            using var stream = file.OpenReadStream();

            return new UploadedFile(file.Name, file.FileName, file.ContentType, file.Length, Convert.ToHexStringLower(SHA256.HashData(stream)));
        }
    }
}