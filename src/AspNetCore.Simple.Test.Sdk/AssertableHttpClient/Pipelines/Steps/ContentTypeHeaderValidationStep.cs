using System;
using System.Collections.Immutable;
using System.Net.Mime;
using AspNetCore.Simple.Test.Sdk.Strategies;
using Extensions.Pack;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetCore.Simple.Test.Sdk
{
    internal static class AddContentTypeHeaderValidationStepExtension
    {
        /// <summary>
        /// Registers the content type header validation step and its dependencies.
        /// </summary>
        public static void AddContentTypeHeaderValidationStep(this IServiceCollection services)
        {
            // 1. Register dependencies
            services.AddAssertOutputBuilder();

            // 2. Register the step itself
            services.AddSingletonIfNotExists<IHttpAssertionStep, ContentTypeHeaderValidationStep>();
        }
    }

    /// <summary>
    /// Validates that the Content-Type HTTP header indicates JSON content.
    /// This prevents attempting to parse binary data (images, PDFs, etc.) as JSON.
    /// Checks the Content-Type header value for application/json - or XML, which the sdk compares as json.
    /// </summary>
    internal sealed class ContentTypeHeaderValidationStep(IAssertOutputBuilder assertOutputBuilder) : IHttpAssertionStep
    {
        private const string IgnoreResponseComparison = "IgnoreResponse";

        /// <inheritdoc />
        public void Execute<TResult>(HttpResponseContext<TResult> context)
        {
            var expectedResultFile = context.ExpectedResultFile;

            // Skip validation if IgnoreResponse flag is set or marker is present (legacy)
            if (context.IgnoreResponse || expectedResultFile.Content.Contains(IgnoreResponseComparison))
            {
                return;
            }

            // Skip validation if no expected result is defined
            if (expectedResultFile.Content.IsNullOrWhiteSpace())
            {
                return;
            }

            // Extract Content-Type from HttpResponseMessage headers directly
            var contentTypeHeader = context.HttpResponseMessage.Content.Headers.ContentType?.ToString();

            // If no Content-Type header found, we cannot validate - continue and let ContentFormatValidationStep handle it
            if (contentTypeHeader.IsNullOrWhiteSpace())
            {
                return;
            }

            // Check if Content-Type contains application/json (may have charset, e.g., "application/json; charset=utf-8")
            var isJsonContentType = contentTypeHeader.Contains(MediaTypeNames.Application.Json, StringComparison.OrdinalIgnoreCase) ||
                                    contentTypeHeader.Contains(MediaTypeNames.Application.ProblemJson, StringComparison.OrdinalIgnoreCase);

            // XML was turned into json right after the call (XmlToJsonConverter) - the steps behind see json
            var isXmlContentType = Serializer.Xml.XmlMediaType.IsXml(contentTypeHeader);

            // A snapshot file speaks one format: *.xml for an XML response, *.json for json. The api answering the
            // other one means the test points at the wrong file - saying so beats a diff between two formats.
            var snapshotFormat = Serializer.Xml.ContentFormats.OfFileName(expectedResultFile.EmbeddedFileName);
            var snapshotFormatMismatch = (snapshotFormat == Serializer.Xml.ContentFormat.Json && isXmlContentType && isJsonContentType.IsFalse()) ||
                                         (snapshotFormat == Serializer.Xml.ContentFormat.Xml && isJsonContentType && isXmlContentType.IsFalse());

            // If content type is JSON (or XML, already converted), continue to next step
            if ((isJsonContentType || isXmlContentType) && snapshotFormatMismatch.IsFalse())
            {
                return;
            }

            // Content-Type header indicates non-JSON content - set failure type and fail early
            context.FailureType = HttpAssertionFailureType.ContentTypeMismatch;

            var expectedJson = expectedResultFile.Content;

            // Show the actual response body (not just the Content-Type header)
            // This helps users see what was returned (HTML error page, XML, etc.)
            var currentJson = context.ContentAsString.IsNotNullOrWhiteSpace()
                                  ? context.ContentAsString
                                  : $"Content-Type: {contentTypeHeader} (no body)";

            var differences = ImmutableList<Difference>.Empty;

            var errorOutput = assertOutputBuilder.BuildOutput(context,
                                                              differences,
                                                              expectedJson,
                                                              currentJson);

            Failure.Fail(errorOutput);
        }
    }
}