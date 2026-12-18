using System;
using Extensions.Pack;

namespace AspNetCore.Simple.Test.Sdk.Serializer.Xml
{
    /// <summary>
    /// Tells XML from everything else - by media type (response) or by the text itself (raw payload).
    /// </summary>
    internal static class XmlMediaType
    {
        public const string ApplicationXml = "application/xml";

        /// <summary>
        /// application/xml, text/xml and every structured syntax suffix (application/problem+xml,
        /// application/atom+xml, ...). Parameters like charset or the media type version (";v=1") are ignored.
        /// </summary>
        public static bool IsXml(string? contentType)
        {
            if (contentType.IsNullOrWhiteSpace())
            {
                return false;
            }

            var mediaType = contentType.Split(';')[0].Trim();

            return mediaType.Equals(ApplicationXml, StringComparison.OrdinalIgnoreCase) ||
                   mediaType.Equals("text/xml", StringComparison.OrdinalIgnoreCase) ||
                   mediaType.EndsWith("+xml", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// True for a json media type (application/json, *+json). Used to decide that an endpoint does NOT
        /// want XML even though it also lists an XML type.
        /// </summary>
        public static bool IsJson(string? contentType)
        {
            if (contentType.IsNullOrWhiteSpace())
            {
                return false;
            }

            var mediaType = contentType.Split(';')[0].Trim();

            return mediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase) ||
                   mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>A raw payload that starts with '&lt;' is XML - json can never start with it.</summary>
        public static bool LooksLikeXml(string? text)
        {
            return text.IsNotNullOrWhiteSpace() && text.AsSpan().TrimStart().StartsWith("<", StringComparison.Ordinal);
        }
    }
}