using System.Collections.Immutable;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Extensions.Pack;

namespace AspNetCore.Simple.Test.Sdk
{
    public static partial class HttpClientAssertExtensions
    {
        public static Task<HttpResponseMessage> AssertOptionsAsync(this HttpClient client,
                                                                   string url,
                                                                   IImmutableDictionary<string, string> expectedHeaders,
                                                                   [CallerFilePath] string callerFilePath = "",
                                                                   [CallerMemberName] string callerMemberName = "",
                                                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            var callingAssembly = Assembly.GetCallingAssembly();

            IImmutableDictionary<string, ImmutableList<string>> expectedHeaderStructure = expectedHeaders.ToImmutableDictionary(item => item.Key, item => item.Value.AsImmutableList());

            return client.AssertOptionsAsync(url, OptionsHeaders.Serialize(expectedHeaderStructure), callingAssembly,
                                             callerFilePath, callerMemberName,
                                             callerLineNumber);
        }

        public static Task<HttpResponseMessage> AssertOptionsAsync(this HttpClient client,
                                                                   string url,
                                                                   IImmutableDictionary<string, ImmutableList<string>> expectedHeaders,
                                                                   [CallerFilePath] string callerFilePath = "",
                                                                   [CallerMemberName] string callerMemberName = "",
                                                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            var callingAssembly = Assembly.GetCallingAssembly();

            return client.AssertOptionsAsync(url, OptionsHeaders.Serialize(expectedHeaders), callingAssembly,
                                             callerFilePath, callerMemberName,
                                             callerLineNumber);
        }

        public static Task<HttpResponseMessage> AssertOptionsAsync(this HttpClient client,
                                                                   string url,
                                                                   string expectedHeadersAsJson,
                                                                   [CallerFilePath] string callerFilePath = "",
                                                                   [CallerMemberName] string callerMemberName = "",
                                                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertOptionsAsync(url, expectedHeadersAsJson, Assembly.GetCallingAssembly(),
                                             callerFilePath, callerMemberName,
                                             callerLineNumber);
        }

        internal static async Task<HttpResponseMessage> AssertOptionsAsync(this HttpClient client,
                                                                           string url,
                                                                           string expectedHeadersAsJson,
                                                                           Assembly callingAssembly,
                                                                           string callerFilePath,
                                                                           string callerMemberName,
                                                                           int callerLineNumber,
                                                                           CancellationToken cancellationToken = default)
        {
            var expectedHeaders = GetService<IJsonStringResolver>(callingAssembly).GetJsonStringFrom<object>(expectedHeadersAsJson, string.Empty, callingAssembly, string.Empty);

            using var request = new HttpRequestMessage(HttpMethod.Options, url);
            var result = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var content = await result.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            TestAssertions.Instance.AreEqual(HttpStatusCode.NoContent,
                                             result.StatusCode,
                                             because: $"An OPTIONS call to {request.RequestUri?.AbsoluteUri} has to answer 204 NoContent - that is how the endpoint advertises which verbs and headers it supports.",
                                             fix: $"Check that the OPTIONS middleware is registered and that the action serving '{request.RequestUri?.AbsoluteUri}' carries the [HttpOptions] attribute.",
                                             expectedName: "HttpStatusCode.NoContent",
                                             actualName: "result.StatusCode",
                                             callerFilePath: callerFilePath,
                                             callerMemberName: callerMemberName,
                                             callerLineNumber: callerLineNumber,
                                             callingAssembly: typeof(HttpClientAssertExtensions).Assembly);

            TestAssertions.Instance.IsNullOrWhiteSpace(content,
                                                       because: "A 204 NoContent answer to OPTIONS must not carry a body - the headers alone are the payload.",
                                                       fix: "Make the OPTIONS action return NoContent() / Results.NoContent() instead of writing a body.",
                                                       valueName: "response content",
                                                       callerFilePath: callerFilePath,
                                                       callerMemberName: callerMemberName,
                                                       callerLineNumber: callerLineNumber,
                                                       callingAssembly: typeof(HttpClientAssertExtensions).Assembly);

            var headers = OptionsHeaders.ReadFrom(result);

            expectedHeaders = OptionsHeaders.AlignNames(expectedHeaders, headers.Keys, callingAssembly,
                                                        callerFilePath, callerMemberName,
                                                        callerLineNumber);

            TestAssertions.Instance.ObjectsAreEqualToJson(expectedObjectAsJson: expectedHeaders,
                                                          currentObject: headers,
                                                          orderFunc: item => item,
                                                          title: string.Empty,
                                                          callingAssembly: callingAssembly,
                                                          differenceFunc: difference => difference,
                                                          curl: string.Empty,
                                                          parameters: [],
                                                          differenceFilter: null,
                                                          writeResponse: false,
                                                          expectedResultParameterName: "expectedHeaders",
                                                          currentResultParameterName: "headers",
                                                          callerFilePath: callerFilePath,
                                                          callerMemberName: callerMemberName,
                                                          callerLineNumber: callerLineNumber);

            return result;
        }
    }
}