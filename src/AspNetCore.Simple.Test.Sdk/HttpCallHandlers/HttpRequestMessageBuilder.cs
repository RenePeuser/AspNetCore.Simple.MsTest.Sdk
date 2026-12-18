using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using AspNetCore.Simple.Test.Sdk.Serializer.Json;
using AspNetCore.Simple.Test.Sdk.Serializer.Xml;
using Extensions.Pack;
using Microsoft.Extensions.DependencyInjection;
using static System.Net.Mime.MediaTypeNames;

namespace AspNetCore.Simple.Test.Sdk
{
    internal static class AddHttpRequestMessageBuilderExtension
    {
        public static void AddHttpRequestMessageBuilder(this IServiceCollection services)
        {
            // Register dependency
            services.AddJsonSerializer();
            services.AddXmlRequestBodyResolver();

            // Register service itself
            services.AddSingletonIfNotExists<IHttpRequestMessageBuilder, HttpRequestMessageBuilder>();
        }
    }

    internal interface IHttpRequestMessageBuilder
    {
        HttpRequestMessage BuildFrom(HttpMethod method,
                                     string uri,
                                     object? payload,
                                     string payloadParameterName);

        HttpRequestMessage BuildFrom(IHttpAssertContext context);
    }

    internal sealed class HttpRequestMessageBuilder(JsonSerializer jsonSerializer,
                                                    IXmlRequestBodyResolver xmlRequestBodyResolver) : IHttpRequestMessageBuilder
    {
        /// <summary>
        /// The XML body that actually went out. Kept on the request because the content is disposed once the
        /// call returns - the curl output has to show the XML, not the json the test wrote.
        /// </summary>
        internal static readonly HttpRequestOptionsKey<string> SentXmlBody = new("AspNetCore.Simple.Test.Sdk.SentXmlBody");

        /// <summary>The multipart form that went out - the curl output prints it as --form arguments.</summary>
        internal static readonly HttpRequestOptionsKey<MultipartForm> SentMultipartForm = new("AspNetCore.Simple.Test.Sdk.SentMultipartForm");

        public HttpRequestMessage BuildFrom(HttpMethod method,
                                            string uri,
                                            object? payload,
                                            string payloadParameterName)
        {
            var content = HasBody(method, payload) ? GetContent() : null;

            var httpRequestMessage = new HttpRequestMessage(method, uri)
            {
                Version = HttpVersion.Version11,
                VersionPolicy = HttpVersionPolicy.RequestVersionOrLower,
                Content = content
            };

            return httpRequestMessage;

            HttpContent GetContent()
            {
                return payload switch
                {
                    string stringContent => new StringContent(stringContent, Encoding.UTF8, GetContentType(method)),
                    InMemoryFileAsStream inMemoryFileAsStream => inMemoryFileAsStream.ToMultipartFormDataContent(payloadParameterName),
                    byte[] byteArray => new ByteArrayContent(byteArray),
                    Stream streamContent => new StreamContent(streamContent),
                    _ => new StringContent(jsonSerializer.Serialize(payload), Encoding.UTF8, Application.Json)
                };
            }
        }

        /// <summary>
        /// A GET without payload must go out without content. An empty StringContent still carries
        /// "Content-Type: application/json" - a real client never sends that, and the api may read it:
        /// media type versioning (Microsoft.AspNetCore.Mvc.Versioning reads Content-Type before Accept)
        /// then sees no version and answers with the default version instead of "Accept: …;v=2".
        /// </summary>
        private static bool HasBody(HttpMethod method,
                                    object? payload)
        {
            if (payload is string text && text.Length == 0)
            {
                // Empty payload: only a method that carries a body keeps the (empty) content
                return method != HttpMethod.Get &&
                       method != HttpMethod.Head &&
                       method != HttpMethod.Delete &&
                       method != HttpMethod.Options &&
                       method != HttpMethod.Trace;
            }

            return payload.IsNotNull();
        }

        private string GetContentType(HttpMethod httpMethod)
        {
            if (httpMethod.EqualsTo(HttpMethod.Patch))
            {
                // JSON Merge Patch (RFC 7386) is used by default cause of simplicity
                return "application/merge-patch+json";
            }

            return Application.Json;
        }

        public HttpRequestMessage BuildFrom(IHttpAssertContext context)
        {
            var payload = context.ResolvedPayload ?? context.PayloadAsJson;

            // The test never says "XML": a raw XML payload, or an endpoint that only reads XML, decides it.
            var xmlBody = payload is { } text && context is not IMultipartFormCarrier { MultipartForm: not null }
                              ? xmlRequestBodyResolver.ResolveXmlBody(context, text)
                              : null;

            HttpRequestMessage httpRequestMessage;

            if (context is IMultipartFormCarrier { MultipartForm: { } multipartForm })
            {
                httpRequestMessage = BuildFrom(context.HttpMethod, context.Url, payload: null, context.PayloadParameterName);
                httpRequestMessage.Content = multipartForm.ToHttpContent();
                httpRequestMessage.Options.Set(SentMultipartForm, multipartForm);
            }
            else if (xmlBody.IsNotNull())
            {
                httpRequestMessage = BuildFrom(context.HttpMethod, context.Url, payload: null, context.PayloadParameterName);
                httpRequestMessage.Content = new StringContent(xmlBody, Encoding.UTF8, XmlMediaType.ApplicationXml);
                httpRequestMessage.Options.Set(SentXmlBody, xmlBody);
            }
            else
            {
                httpRequestMessage = BuildFrom(context.HttpMethod,
                                               context.Url,
                                               payload,
                                               context.PayloadParameterName);
            }

            AddRequestHeaders(httpRequestMessage, context.RequestHeaders);

            return httpRequestMessage;
        }

        /// <summary>
        /// Applies the caller's custom request headers. TryAddWithoutValidation keeps non-standard test
        /// headers (X-Correlation-Id and friends) from being rejected by HttpClient's header validation.
        ///
        /// <para>
        /// Content-Type, Content-Language and the other content headers live on the CONTENT in HttpClient - the
        /// request headers refuse them. Ignoring that refusal sent the request without the header the test reads,
        /// so a content header replaces the content's own value, and a header neither side accepts fails.
        /// </para>
        /// </summary>
        private static void AddRequestHeaders(HttpRequestMessage httpRequestMessage,
                                              IReadOnlyDictionary<string, string>? headers)
        {
            if (headers.IsNull())
            {
                return;
            }

            foreach (var (key, value) in headers)
            {
                if (httpRequestMessage.Headers.TryAddWithoutValidation(key, value))
                {
                    continue;
                }

                var content = httpRequestMessage.Content;

                if (content.IsNotNull())
                {
                    content.Headers.Remove(key);

                    if (content.Headers.TryAddWithoutValidation(key, value))
                    {
                        continue;
                    }
                }

                throw new InvalidOperationException($"The header '{key}' cannot be sent with this {httpRequestMessage.Method} request - HttpClient refuses it, so the request would go out without it. Remove WithHeader(\"{key}\", …) or check the header name.");
            }
        }
    }
}