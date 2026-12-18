using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters.Xml;

namespace MinimalApi.Xml.XmlSupport
{
    // ═══════════════════════════════════════════════════════════════════════════════════
    // 🎯 XML FOR MINIMAL API
    // ═══════════════════════════════════════════════════════════════════════════════════
    //
    // Minimal api reads and writes json only. These three pieces make the sample speak XML
    // without touching the endpoints' code:
    // - XmlBody.ReadAsync      - BindAsync of the request models reads the XML body
    // - XmlResponseFilter      - turns Results.Ok/Created/NotFound/... into an XML response
    // - XmlWriter.WriteProblem - the error middleware writes application/problem+xml

    internal static class XmlBody
    {
        /// <summary>Reads the request body as XML into <typeparamref name="T"/> (XmlSerializer).</summary>
        public static async ValueTask<T?> ReadAsync<T>(HttpContext context)
        {
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8);
            var xml = await reader.ReadToEndAsync(context.RequestAborted).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(xml))
            {
                return default;
            }

            if (!xml.TrimStart().StartsWith('<'))
            {
                throw new BadHttpRequestException($"The body of {typeof(T).Name} has to be XML (application/xml).", StatusCodes.Status415UnsupportedMediaType);
            }

            using var stringReader = new StringReader(xml);
            using var xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });

            return (T?)new XmlSerializer(typeof(T)).Deserialize(xmlReader);
        }
    }

    /// <summary>
    /// Group filter: every value result (Results.Ok(x), Created, NotFound(x), BadRequest(x)) and every plain
    /// return value is written as XML instead of json. Results without a value (NoContent, Unauthorized) pass.
    /// </summary>
    internal sealed class XmlResponseFilter : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context,
                                                    EndpointFilterDelegate next)
        {
            var result = await next(context).ConfigureAwait(false);

            return result switch
            {
                null => null,
                IValueHttpResult valueResult and IStatusCodeHttpResult statusResult => new XmlHttpResult(valueResult.Value,
                                                                                                         statusResult.StatusCode ?? StatusCodes.Status200OK,
                                                                                                         result.GetType().GetProperty("Location")?.GetValue(result) as string),
                IResult => result,
                _ => new XmlHttpResult(result, StatusCodes.Status200OK, null)
            };
        }
    }

    internal sealed class XmlHttpResult(object? value,
                                        int statusCode,
                                        string? location) : IResult
    {
        public Task ExecuteAsync(HttpContext httpContext)
        {
            httpContext.Response.StatusCode = statusCode;

            if (!string.IsNullOrWhiteSpace(location))
            {
                httpContext.Response.Headers.Location = location;
            }

            if (value is null)
            {
                return Task.CompletedTask;
            }

            httpContext.Response.ContentType = "application/xml; charset=utf-8";

            // No RequestAborted here: a cancelled call would leave a half-started response the error middleware
            // then fails to overwrite - the json writer of minimal api does not pass it either
            return httpContext.Response.WriteAsync(XmlText.Write(value));
        }
    }

    internal static class XmlText
    {
        /// <summary>
        /// XmlSerializer first - what a real XML api uses. It cannot write a dictionary, so a type holding one
        /// falls back to a plain element writer: properties become elements, dictionary keys element names.
        /// </summary>
        public static string Write(object value)
        {
            if (value is ProblemDetails problemDetails)
            {
                return WriteProblem(problemDetails);
            }

            try
            {
                var settings = new XmlWriterSettings { OmitXmlDeclaration = true, Encoding = new UTF8Encoding(false) };
                using var stringWriter = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
                using (var xmlWriter = System.Xml.XmlWriter.Create(stringWriter, settings))
                {
                    new XmlSerializer(value.GetType()).Serialize(xmlWriter, value);
                }

                return stringWriter.ToString();
            }
            catch (InvalidOperationException)
            {
                return ToElement(value.GetType().Name, value).ToString(SaveOptions.DisableFormatting);
            }
        }

        /// <summary>application/problem+xml exactly as mvc writes it (urn:ietf:rfc:7807).</summary>
        public static string WriteProblem(ProblemDetails problemDetails)
        {
            object wrapper = problemDetails is ValidationProblemDetails validationProblemDetails
                                 ? new ValidationProblemDetailsWrapper(validationProblemDetails)
                                 : new ProblemDetailsWrapper(problemDetails);

            var settings = new XmlWriterSettings { OmitXmlDeclaration = true, Encoding = new UTF8Encoding(false) };
            using var stringWriter = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
            using (var xmlWriter = System.Xml.XmlWriter.Create(stringWriter, settings))
            {
                new XmlSerializer(wrapper.GetType()).Serialize(xmlWriter, wrapper);
            }

            return stringWriter.ToString();
        }

        private static XElement ToElement(string name,
                                          object? value)
        {
            var element = new XElement(XmlConvert.EncodeLocalName(name));

            switch (value)
            {
                case null:
                    return element;
                case string or ValueType:
                    element.Value = Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;

                    return element;
                case IDictionary dictionary:
                    foreach (DictionaryEntry entry in dictionary)
                    {
                        element.Add(ToElement(Convert.ToString(entry.Key, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty, entry.Value));
                    }

                    return element;
                case IEnumerable enumerable:
                    foreach (var item in enumerable)
                    {
                        element.Add(ToElement(item is null ? "null" : ItemName(item.GetType()), item));
                    }

                    return element;
            }

            foreach (var property in value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.GetIndexParameters().Length == 0))
            {
                element.Add(ToElement(property.Name, property.GetValue(value)));
            }

            return element;
        }

        // XmlSerializer's item names: <string>, <int>, else the type name
        private static string ItemName(Type type)
        {
            return type == typeof(string) ? "string" : type == typeof(int) ? "int" : type == typeof(long) ? "long" : type.Name;
        }
    }

    /// <summary>Marks an endpoint group as XML: the response filter plus "application/xml" as its only response format.</summary>
    internal static class XmlEndpointConventionExtensions
    {
        public static TBuilder WithXmlResponses<TBuilder>(this TBuilder builder)
            where TBuilder : IEndpointConventionBuilder
        {
            builder.AddEndpointFilter(new XmlResponseFilter());

            return builder;
        }
    }
}