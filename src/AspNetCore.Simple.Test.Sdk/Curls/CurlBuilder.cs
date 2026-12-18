using System;
using System.Collections.Generic;
using System.Linq;
using Extensions.Pack;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AspNetCore.Simple.Test.Sdk
{
    internal static class AddCurlBuilderExtension
    {
        public static void AddCurlBuilder(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<ICurlBuilder, CurlBuilder>();
        }
    }

    internal interface ICurlBuilder
    {
        /// <summary>
        /// Builds a curl command from HTTP response context interface.
        /// Non-generic overload for use with IHttpResponseContext.
        /// </summary>
        string BuildFrom(IHttpResponseContext context);

        /// <summary>
        /// Builds a curl command from HTTP assert context interface.
        /// Use this overload when no response is available yet (e.g., endpoint validation errors).
        /// </summary>
        string BuildFrom(IHttpAssertContext context);
    }

    internal sealed class CurlBuilder : ICurlBuilder
    {
        public string BuildFrom(IHttpResponseContext context)
        {
            var httpRequestMessage = context.HttpResponseMessage.RequestMessage;

            if (httpRequestMessage.IsNull())
            {
                return string.Empty;
            }

            var curl = BuildCurlFromResponse(context).Flatten(@$" \{Environment.NewLine}");

            return curl;
        }

        public string BuildFrom(IHttpAssertContext context)
        {
            var curl = BuildCurlFromContext(context).Flatten(@$" \{Environment.NewLine}");

            return curl;
        }

        private static IEnumerable<string> BuildCurlFromResponse(IHttpResponseContext context)
        {
            var httpRequestMessage = context.HttpResponseMessage.RequestMessage!;
            var payloadAsJson = context.ResolvedPayload ?? context.PayloadAsJson ?? string.Empty;
            var showTokenInCurl = context.ShowTokenInCurl;

            // base curl call
            yield return "curl";
            yield return "--location";
            yield return $"--request {httpRequestMessage.Method} '{httpRequestMessage.RequestUri}'";

            // Handle all headers from the actual request message
            foreach (var requestMessageHeader in httpRequestMessage.Headers)
            {
                // Authorization header needs special handling - mask the token unless ShowTokenInCurl is true
                if (requestMessageHeader.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                {
                    var authValue = requestMessageHeader.Value.Flatten(", ");

                    // Parse scheme and token from "Bearer <token>" format
                    var parts = authValue.Split(' ', 2);

                    if (parts.Length == 2 && !showTokenInCurl)
                    {
                        yield return $"--header 'Authorization: {parts[0]} Sorry i am secret :)'";
                    }
                    else
                    {
                        yield return $"--header 'Authorization: {authValue}'";
                    }

                    continue;
                }

                yield return $"--header '{requestMessageHeader.Key}: {requestMessageHeader.Value.Flatten(", ")}'";
            }

            if (httpRequestMessage.Options.TryGetValue(HttpRequestMessageBuilder.SentMultipartForm, out var sentMultipartForm))
            {
                // curl sets "Content-Type: multipart/form-data; boundary=…" itself for --form
                foreach (var formArgument in sentMultipartForm.ToCurlArguments())
                {
                    yield return formArgument;
                }

                yield break;
            }

            if (httpRequestMessage.Options.TryGetValue(HttpRequestMessageBuilder.SentXmlBody, out var sentXmlBody))
            {
                yield return "--header 'Content-Type: application/xml'";
                yield return $"--data-raw '{sentXmlBody}'";

                yield break;
            }

            if (payloadAsJson.IsNotNullOrWhiteSpace())
            {
                string flattenedJson;

                try
                {
                    var token = JToken.Parse(payloadAsJson);
                    flattenedJson = token.ToString(Formatting.None);
                }
                catch (JsonReaderException)
                {
                    // If JSON parsing fails (e.g., invalid JSON like "[}"), use the raw payload
                    flattenedJson = payloadAsJson;
                }

                yield return "--header 'Content-Type: application/json'";
                yield return $"--data-raw '{flattenedJson}'";
            }
        }

        private static IEnumerable<string> BuildCurlFromContext(IHttpAssertContext context)
        {
            // Build full URL from client base address and relative URL
            var fullUrl = context.Client.BaseAddress.IsNotNull()
                              ? new Uri(context.Client.BaseAddress, context.Url).ToString()
                              : context.Url;

            var authenticationHeaderValue = context.Client.DefaultRequestHeaders.Authorization;
            var showTokenInCurl = context.ShowTokenInCurl;
            var payloadAsJson = context.ResolvedPayload ?? string.Empty;

            // base curl call
            yield return "curl";
            yield return "--location";
            yield return $"--request {context.HttpMethod.Method} '{fullUrl}'";

            // Per-request credentials (WithBearerToken / WithoutAuthorization) win over the client's default, exactly
            // like HttpClient merges them when sending. An empty value means "sent without credentials".
            var requestAuthorization = context.RequestHeaders?.Where(header => header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                                              .Select(header => header.Value)
                                              .FirstOrDefault();

            if (requestAuthorization is not null)
            {
                var parts = requestAuthorization.Split(' ', 2);

                if (parts.Length == 2)
                {
                    yield return $"--header 'Authorization: {parts[0]} {(showTokenInCurl ? parts[1] : "Sorry i am secret :)")}'";
                }
                else if (parts[0].Length > 0)
                {
                    yield return $"--header 'Authorization: {(showTokenInCurl ? parts[0] : "Sorry i am secret :)")}'";
                }
            }
            // Add authorization header if present - RESPECT ShowTokenInCurl flag
            else if (authenticationHeaderValue.IsNotNull())
            {
                var token = showTokenInCurl ? authenticationHeaderValue.Parameter : "Sorry i am secret :)";

                yield return $"--header 'Authorization: {authenticationHeaderValue.Scheme} {token}'";
            }

            // Add payload if present
            if (payloadAsJson.IsNotNullOrWhiteSpace())
            {
                string flattenedJson;

                try
                {
                    var token = JToken.Parse(payloadAsJson);
                    flattenedJson = token.ToString(Formatting.None);
                }
                catch (JsonReaderException)
                {
                    // If JSON parsing fails (e.g., invalid JSON like "[}"), use the raw payload
                    flattenedJson = payloadAsJson;
                }

                yield return "--header 'Content-Type: application/json'";
                yield return $"--data-raw '{flattenedJson}'";
            }
        }
    }
}