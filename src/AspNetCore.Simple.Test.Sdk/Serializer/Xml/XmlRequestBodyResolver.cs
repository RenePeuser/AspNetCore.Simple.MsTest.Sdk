using System;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using AspNetCore.Simple.Test.Sdk.Serializer.Json;
using AspNetCore.Simple.Test.Sdk.Validation;
using Extensions.Pack;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AspNetCore.Simple.Test.Sdk.Serializer.Xml
{
    internal static class AddXmlRequestBodyResolverExtension
    {
        public static void AddXmlRequestBodyResolver(this IServiceCollection services)
        {
            services.AddEndpointProvider();
            services.AddJsonSerializer();
            services.AddSingletonIfNotExists<IXmlRequestBodyResolver, XmlRequestBodyResolver>();
        }
    }

    internal interface IXmlRequestBodyResolver
    {
        /// <summary>
        /// The XML to send instead of <paramref name="payload"/>, or <c>null</c> when the payload goes out as it is
        /// (json). Raw XML is always sent as XML; a json payload only when the endpoint reads XML and not json and
        /// declares the body type to read it into.
        /// </summary>
        string? ResolveXmlBody(IHttpAssertContext context,
                               string payload);

        /// <summary>
        /// The format the endpoint reads its body in: a Content-Type the test sets, else what the endpoint declares,
        /// else its mvc input formatters. <see cref="ContentFormat.Unknown"/> when nothing decides (both formats are
        /// read, or no information at all).
        /// </summary>
        ContentFormat RequestFormatOf(IHttpAssertContext context,
                                      EndpointInfo endpoint);

        /// <summary>The flavour the api reads and writes XML with - XmlSerializer unless it registered DataContract.</summary>
        XmlFlavour Flavour { get; }
    }

    internal enum XmlFlavour
    {
        XmlSerializer,
        DataContractSerializer
    }

    /// <summary>
    /// Decides the request format WITHOUT the test saying so. A test writes <c>Accepts(person)</c> the same way
    /// for a json and an XML api; this resolver looks at what the endpoint reads:
    /// <list type="number">
    /// <item>Raw XML payload (starts with '&lt;') - sent as application/xml.</item>
    /// <item>The endpoint declares request content types ([Consumes], Accepts&lt;T&gt;("application/xml")) - XML
    /// when they name XML and no json.</item>
    /// <item>Otherwise the api's mvc input formatters - XML when there is an XML formatter and no json one.</item>
    /// </list>
    /// A Content-Type header the test sets itself (WithHeader) overrides 2. and 3. - XML or not, as it says.
    /// A json payload for an XML endpoint is read into the endpoint's body type with the api's json options and
    /// written with the api's own XML flavour, so placeholders, embedded json files and Accepts(obj) keep working.
    /// </summary>
    internal sealed class XmlRequestBodyResolver(IEndpointProvider endpointProvider,
                                                 IServiceProvider serviceProvider,
                                                 JsonSerializerOptions jsonSerializerOptions) : IXmlRequestBodyResolver
    {
        private readonly Lazy<(bool ReadsXml, bool ReadsJson, XmlFlavour Flavour)> _mvcFormatters = new(() => InspectMvcFormatters(serviceProvider));

        public XmlFlavour Flavour => _mvcFormatters.Value.Flavour;

        public string? ResolveXmlBody(IHttpAssertContext context,
                                      string payload)
        {
            if (XmlMediaType.LooksLikeXml(payload))
            {
                return payload;
            }

            if (payload.IsNullOrWhiteSpace())
            {
                return null;
            }

            var endpoint = endpointProvider.FindEndpointFor(context.HttpMethod.Method, context.Url, context.ApiVersion);

            if (endpoint.IsNull())
            {
                return null;
            }

            // A Content-Type the test sets itself decides the format - it is never second-guessed
            var explicitContentType = context.RequestHeaders?.FirstOrDefault(header => header.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)).Value;
            var readsXml = explicitContentType.IsNotNullOrWhiteSpace()
                               ? XmlMediaType.IsXml(explicitContentType)
                               : EndpointReadsXml(endpoint);

            if (readsXml.IsFalse())
            {
                return null;
            }

            // An endpoint without a body parameter never reads the body - there is nothing to transcode
            if (endpoint.RequestBodyType is not { } bodyType)
            {
                return null;
            }

            var body = System.Text.Json.JsonSerializer.Deserialize(payload, bodyType, jsonSerializerOptions);

            return Serialize(body, bodyType, Flavour);
        }

        public ContentFormat RequestFormatOf(IHttpAssertContext context,
                                             EndpointInfo endpoint)
        {
            var explicitContentType = context.RequestHeaders?.FirstOrDefault(header => header.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)).Value;

            if (explicitContentType.IsNotNullOrWhiteSpace())
            {
                return ContentFormats.OfContentType(explicitContentType);
            }

            if (endpoint.RequestContentTypes.Any())
            {
                return ContentFormats.OfContentTypes(endpoint.RequestContentTypes);
            }

            var (readsXml, readsJson, _) = _mvcFormatters.Value;

            return ContentFormats.OfContentTypes((readsXml ? [XmlMediaType.ApplicationXml] : Array.Empty<string>())
                                                 .Concat(readsJson ? ["application/json"] : Array.Empty<string>()));
        }

        private bool EndpointReadsXml(EndpointInfo endpoint)
        {
            if (endpoint.RequestContentTypes.Any())
            {
                return endpoint.RequestContentTypes.Any(XmlMediaType.IsXml) &&
                       endpoint.RequestContentTypes.Any(XmlMediaType.IsJson).IsFalse();
            }

            var (readsXml, readsJson, _) = _mvcFormatters.Value;

            return readsXml && readsJson.IsFalse();
        }

        /// <summary>Writes <paramref name="body"/> as XML the way the api's formatter reads it.</summary>
        internal static string Serialize(object? body,
                                         Type bodyType,
                                         XmlFlavour flavour)
        {
            var settings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),
                OmitXmlDeclaration = true,
                Indent = false
            };

            using var stringWriter = new Utf8StringWriter();
            using (var xmlWriter = XmlWriter.Create(stringWriter, settings))
            {
                if (flavour == XmlFlavour.DataContractSerializer)
                {
                    new DataContractSerializer(bodyType).WriteObject(xmlWriter, body);
                }
                else
                {
                    // No xsi/xsd declarations - they carry nothing and only blow up the curl output
                    var namespaces = new XmlSerializerNamespaces();
                    namespaces.Add(string.Empty, string.Empty);

                    new XmlSerializer(bodyType).Serialize(xmlWriter, body, namespaces);
                }
            }

            return stringWriter.ToString();
        }

        private static (bool ReadsXml, bool ReadsJson, XmlFlavour Flavour) InspectMvcFormatters(IServiceProvider serviceProvider)
        {
            var inputFormatters = serviceProvider.GetService<IOptions<MvcOptions>>()?.Value.InputFormatters;

            if (inputFormatters.IsNull())
            {
                return (false, true, XmlFlavour.XmlSerializer);
            }

            var names = inputFormatters.Select(formatter => formatter.GetType().Name).ToList();

            var readsXml = names.Any(name => name.Contains("Xml", StringComparison.OrdinalIgnoreCase));
            var readsJson = names.Any(name => name.Contains("Json", StringComparison.OrdinalIgnoreCase));

            var flavour = names.Any(name => name.Contains("DataContract", StringComparison.OrdinalIgnoreCase)) &&
                          names.Any(name => name.StartsWith("XmlSerializer", StringComparison.OrdinalIgnoreCase)).IsFalse()
                              ? XmlFlavour.DataContractSerializer
                              : XmlFlavour.XmlSerializer;

            return (readsXml, readsJson, flavour);
        }

        private sealed class Utf8StringWriter : StringWriter
        {
            public Utf8StringWriter() : base(System.Globalization.CultureInfo.InvariantCulture)
            {
            }

            public override Encoding Encoding => new UTF8Encoding(false);
        }
    }
}