using System.Text;
using Extensions.Pack;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetCore.Simple.Test.Sdk.Outputs.Strategies.Http
{
    internal static class AddContentTypeMismatchOutputStrategyExtension
    {
        /// <summary>
        /// Registers the content type mismatch output strategy.
        /// </summary>
        public static void AddContentTypeMismatchOutputStrategy(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<IHttpFailureOutputStrategy, ContentTypeMismatchOutputStrategy>();
        }
    }

    /// <summary>
    /// Strategy for handling content type mismatch failures.
    /// Indicates that the Content-Type header doesn't match expected JSON
    /// (e.g., received text/html, image/*, etc. instead of application/json).
    /// </summary>
    internal sealed class ContentTypeMismatchOutputStrategy(ITextDecorator textDecorator,
                                                            IHttpFailureOutputHelper outputHelper) : IHttpFailureOutputStrategy
    {
        public bool CanHandle(HttpAssertionFailureType failureType)
        {
            return failureType == HttpAssertionFailureType.ContentTypeMismatch;
        }

        public void BuildHeader(StringBuilder sb,
                                IHttpResponseContext context)
        {
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine(textDecorator.Error("══════════════════════════════════════════════════════════════"));
            sb.AppendLine(textDecorator.Error(OutputSymbol.Document, "CONTENT TYPE MISMATCH"));
            sb.AppendLine(textDecorator.Error("══════════════════════════════════════════════════════════════"));
            sb.AppendLine();

            outputHelper.BuildTestInfoSection(sb, context, textDecorator);

            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Warning, "Failure Details"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();

            // Extract actual Content-Type from response
            var actualContentType = context.HttpResponseMessage.Content.Headers.ContentType?.ToString() ?? "unknown";

            // The snapshot file says which format the test expects: *.xml for an XML api, *.json for json.
            var snapshotFile = context.ExpectedResultFile?.EmbeddedFileName ?? string.Empty;
            var expectsXml = Serializer.Xml.ContentFormats.OfFileName(snapshotFile) == Serializer.Xml.ContentFormat.Xml;
            var actualIsXml = Serializer.Xml.XmlMediaType.IsXml(actualContentType);
            var actualIsJson = Serializer.Xml.XmlMediaType.IsJson(actualContentType);

            sb.AppendLine(expectsXml ? "The Content-Type header indicates non-XML content." : "The Content-Type header indicates non-JSON content.");
            sb.AppendLine();
            sb.AppendLine($"{"Expected",-10} : {(expectsXml ? "application/xml" : "application/json")}");
            sb.AppendLine($"{"Actual",-10} : {actualContentType}");
            sb.AppendLine();

            if (expectsXml && actualIsJson)
            {
                sb.AppendLine($"The snapshot '{snapshotFile}' is XML, but the api answers json. Use a *.json snapshot.");
                sb.AppendLine();
            }
            else if (expectsXml.IsFalse() && actualIsXml)
            {
                sb.AppendLine($"The api answers XML, but the snapshot '{snapshotFile}' is json. Use a *.xml snapshot.");
                sb.AppendLine();
            }
        }
    }
}