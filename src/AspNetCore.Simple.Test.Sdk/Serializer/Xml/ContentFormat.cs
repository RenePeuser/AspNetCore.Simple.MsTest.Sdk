using System;
using System.Collections.Generic;
using System.Linq;
using Extensions.Pack;

namespace AspNetCore.Simple.Test.Sdk.Serializer.Xml
{
    /// <summary>The wire format of a body, payload file or snapshot file.</summary>
    internal enum ContentFormat
    {
        /// <summary>Nothing says which format it is - no extension, or an api that declares none.</summary>
        Unknown,

        Json,

        Xml
    }

    /// <summary>
    /// A request or response body and the file that stands for it have to speak the same format: an XML api is
    /// tested with *.xml payloads and *.xml snapshots, a json api with *.json. Never a mix.
    /// </summary>
    internal static class ContentFormats
    {
        /// <summary>The format a payload or snapshot file reference names by its extension.</summary>
        public static ContentFormat OfFileName(string? fileName)
        {
            if (fileName.IsNullOrWhiteSpace())
            {
                return ContentFormat.Unknown;
            }

            var name = fileName.Trim().Trim('"');

            if (name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            {
                return ContentFormat.Xml;
            }

            return name.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ? ContentFormat.Json : ContentFormat.Unknown;
        }

        /// <summary>The format declared content types agree on - XML when they name XML and no json, and the other way round.</summary>
        public static ContentFormat OfContentTypes(IEnumerable<string> contentTypes)
        {
            var types = contentTypes.ToList();
            var hasXml = types.Any(XmlMediaType.IsXml);
            var hasJson = types.Any(XmlMediaType.IsJson);

            if (hasXml && hasJson.IsFalse())
            {
                return ContentFormat.Xml;
            }

            return hasJson && hasXml.IsFalse() ? ContentFormat.Json : ContentFormat.Unknown;
        }

        public static ContentFormat OfContentType(string? contentType)
        {
            return contentType.IsNullOrWhiteSpace() ? ContentFormat.Unknown : OfContentTypes([contentType]);
        }
    }
}