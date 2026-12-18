using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;
using AspNetCore.Simple.Test.Sdk.Outputs.Builders;
using AspNetCore.Simple.Test.Sdk.Validation;
using Extensions.Pack;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetCore.Simple.Test.Sdk
{
    public static class AddAssertableHttpClientExtension
    {
        /// <summary>
        /// The one entry point of the sdk: registers every service it needs and its settings. Nothing else
        /// has to be called - once the host starts, the static asserts resolve from this very container.
        /// Calling it more than once is safe; every <paramref name="configureSettings"/> is applied in call order.
        /// </summary>
        /// <param name="services">The service collection to register into.</param>
        /// <param name="configuration">Configuration the <c>TestSdkSettings</c> section is bound from.</param>
        /// <param name="configureSettings">Code-only settings (json options, difference filters, ...) applied on top of the configuration.</param>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddAssertableHttpClient(this IServiceCollection services,
                                                   IConfiguration configuration,
                                                   Action<TestSdkSettings>? configureSettings = null)
        {
            // The last frame where the consumer is still the caller - see ITextDecoratorProvider.
            services.AddAssertableHttpClient(configuration, configureSettings, Assembly.GetCallingAssembly());
        }

        /// <param name="services">The service collection to register into.</param>
        /// <param name="configuration">Configuration the <c>TestSdkSettings</c> section is bound from.</param>
        /// <param name="configureSettings">Code-only settings applied on top of the configuration.</param>
        /// <param name="consumerAssembly">
        /// The test assembly the sdk is serving. <c>ApiTestBase&lt;T&gt;</c> hands its own caller in
        /// because otherwise the "calling assembly" would be the sdk.
        /// </param>
        internal static void AddAssertableHttpClient(this IServiceCollection services,
                                                     IConfiguration configuration,
                                                     Action<TestSdkSettings>? configureSettings,
                                                     Assembly consumerAssembly)
        {
            // 1. The one settings instance first - every registration below depends on it
            services.AddTestSdkSettings(configuration, configureSettings);

            // 2. Register all dependencies via their own extensions
            services.AddTextDecorator(consumerAssembly);
            services.AddHttpOutputFormatter();
            services.AddCurlBuilder();
            services.AddPrimitiveTypeConverter();
            services.AddJsonDiffer();
            services.AddResponseWriter();
            services.AddWriteResponseService();
            services.AddHttpCallHandler();
            services.AddAssertService(consumerAssembly);
            services.AddParameterReplacer();
            services.AddHttpAssertionPipeline();
            services.AddEmbeddedFileLocalizer(configuration);
            services.AddApiVersionResolver();
            services.AddEndpointValidator();
            services.AddEmptyAnonymousObjectDetector();
            services.AddJsonFileExtensionValidator();
            services.AddJsonTypeMismatchOutputBuilder();
            services.AddAssertOutputHelper();
            services.AddJsonStringResolver();

            // 3. Register error handling strategy (with all specific handlers)
            services.AddTestErrorHandlingStrategy();

            // 4. Register the service itself
            services.AddSnapshotReferenceGuard();
            services.AddSingletonIfNotExists<IAssertableHttpClient, AssertableHttpClient>();

            // 5. Hand the started host's provider to the static asserts - no manual Setup call
            services.AddServiceProviderHandover();
        }
    }

    /// <summary>
    /// Represents an HTTP client with assertion capabilities for API testing.
    /// Core service that performs HTTP calls with automatic response assertions.
    /// The HTTP method (GET, POST, PUT, PATCH, DELETE) is determined by the context.
    /// </summary>
    public interface IAssertableHttpClient
    {
        /// <summary>
        /// Performs an HTTP request and asserts the response against an expected result.
        /// The HTTP method is determined by the context's HttpMethod property.
        /// </summary>
        /// <typeparam name="TResult">The expected result type to deserialize the response to.</typeparam>
        /// <param name="context">The assertion context containing all request parameters including the HTTP method.</param>
        /// <returns>A task containing the deserialized response.</returns>
        Task<TResult> AssertAsync<TResult>(HttpAssertContext<TResult> context);
    }

    /// <summary>
    /// Implementation of <see cref="IAssertableHttpClient"/> that contains the core assertion logic.
    /// This class encapsulates all dependencies needed for HTTP assertions.
    /// All dependencies are injected via the primary constructor for testability and flexibility.
    /// </summary>
#pragma warning disable IDE0060 // Remove unused parameter
    internal sealed class AssertableHttpClient(IHttpCallHandler httpCallHandler,
                                               IParameterReplacer parameterReplacementService,
                                               IHttpAssertionPipeline httpAssertionPipeline,
                                               IPrimitiveTypeConverter primitiveTypeConverter,
                                               JsonSerializerOptions jsonSerializerOptions,
                                               IEndpointValidator endpointValidator,
                                               IWriteResponseService writeResponseService,
                                               ITestErrorHandlingStrategy testErrorHandlingStrategy,
                                               ISnapshotReferenceGuard snapshotReferenceGuard) : IAssertableHttpClient
#pragma warning restore IDE0060 // Remove unused parameter
    {
        /// <inheritdoc />
        public async Task<TResult> AssertAsync<TResult>(HttpAssertContext<TResult> context)
        {
            // The response context only comes into existence once the call came back. Handing the
            // request context to the error strategy for a failure that happened AFTER the response
            // arrived is why the default handler printed "[Response not available yet]" while the body
            // was sitting right there. The reporter carries the richest context known at any moment.
            var reporter = new AssertContextReporter(context);

            try
            {
                var result = await AssertInternalAsync(context, reporter).ConfigureAwait(false);

                return result;
            }
            catch (Exception exception) when (Failure.IsFailure(exception)) // If assert failed that is fine
            {
                throw;
            }
            catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
            {
                // The caller cancelled (test timeout, cancelled test run) - that is not a finding about the
                // API. Reporting it as an assertion failure would print a misleading error analysis.
                throw;
            }
#pragma warning disable CA1031
            catch (Exception exception)
#pragma warning restore CA1031
            {
                // GLOBAL EXCEPTION HANDLER USING STRATEGY PATTERN
                // Delegate exception handling to the error handling strategy
                // The strategy will find the appropriate handler (ProblemDetailsErrorHandler, DefaultErrorHandler, etc.)
                // and return a formatted error message
                var errorOutput = await testErrorHandlingStrategy.HandleAsync(reporter.Context, exception).ConfigureAwait(false);

                Failure.Fail(errorOutput);

                throw; // Never reached, but required for compiler
            }
        }

        /// <summary>
        /// Holds the most complete context seen so far. An async method cannot hand a value back through
        /// an out parameter, and the response context is built deep inside the call.
        /// </summary>
        private sealed class AssertContextReporter(IHttpAssertContext context)
        {
            public IHttpAssertContext Context { get; set; } = context;
        }

        private async Task<TResult> AssertInternalAsync<TResult>(HttpAssertContext<TResult> context,
                                                                 AssertContextReporter reporter)
        {
            // 0. A payload or snapshot reference that resolved to nothing must never travel further:
            //    EmbeddedFileInfo.Content then still holds the file NAME, and the downstream lookup
            //    matches manifest names by substring - "Persons.json" binds to "GetAllPersons.json"
            //    and the test goes green against a foreign snapshot.
            EnsureReferencedFilesExist(context);

            // A file that exists but is not parseable json must say so. Otherwise the shape checks look
            // at the first character only and report a structure mismatch for a plain syntax error.
            EnsureReferencedFilesAreParseable(context);

            // An *.xml snapshot holds the XML the api writes. It is compared as the json that XML stands for - the
            // very conversion the response goes through - so both sides of the diff are shaped the same way.
            context = ConvertXmlSnapshot(context);
            reporter.Context = context;

            // 1. Validate endpoint request to real world
            endpointValidator.Validate<TResult>(context, routeOnly: context.ValidateRouteOnly);

            // 2. Call the endpoint using context (contains resolved URL, resolved payload, etc.)
            using var httpResponseMessage = await httpCallHandler.CallAsync(context, context.CancellationToken).ConfigureAwait(false);

            // 3. Minimal data preparation
            var contentAsString = await httpResponseMessage.Content.ReadAsStringAsync(context.CancellationToken).ConfigureAwait(false);

            // An XML api is compared exactly like a json api: its body becomes the json the same api would
            // have written, shaped by TResult. From here on nothing knows the body was XML.
            var xmlContent = XmlContentOf(httpResponseMessage, contentAsString);
            contentAsString = ConvertXmlBody<TResult>(httpResponseMessage, contentAsString, context);

            var resolvedParametersJsonString = parameterReplacementService.ResolveParameters(contentAsString, context.Parameters);
            var absoluteUrl = httpResponseMessage.RequestMessage?.RequestUri?.AbsoluteUri ?? string.Empty;

            // Check if status code matches expectations:
            // 1. If ExpectedHttpStatusCode is explicitly set (not null), check exact match
            // 2. Otherwise, fallback to category check (2xx vs 4xx/5xx) for backward compatibility
            var actualStatusCode = (int)httpResponseMessage.StatusCode;

            var isExpectedStatusCode = context.ExpectedHttpStatusCode.HasValue
                                           ? actualStatusCode == (int)context.ExpectedHttpStatusCode.Value
                                           : httpResponseMessage.IsSuccessStatusCode == context.IsSuccessStatusCode;

            // 4. Deserialize the response to TResult (this is what the user gets back - never modified!)
            var targetType = typeof(TResult);
            var targetIsPrimitiveType = targetType.IsPrimitive || targetType.EqualsTo(typeof(string));

            TResult? currentResult;
            var deserializationFailed = false;

            try
            {
                currentResult = targetIsPrimitiveType
                                    ? primitiveTypeConverter.ConvertTo<TResult>(resolvedParametersJsonString)
                                    : resolvedParametersJsonString.IsNullOrWhiteSpace()
                                        ? "{}".FromJsonStringAs<TResult>(jsonSerializerOptions)
                                        : resolvedParametersJsonString.FromJsonStringAs<TResult>(jsonSerializerOptions);
            }
            catch (JsonException)
            {
                // Deserialization failed - set flag and continue with default value
                // The pipeline (StatusCodeValidationStep) will handle the error if status code is wrong
                // Otherwise, JsonComparisonStep will catch it
                deserializationFailed = true;
                currentResult = default;
            }

            // Build context with deserialized result - HttpResponseMessage stays alive until pipeline completes
            var responseContext = new HttpResponseContext<TResult>
            {
                AbsoluteUrl = absoluteUrl,
                ApiVersion = context.ApiVersion,
                CallerFilePath = context.CallerFilePath,
                CallerLineNumber = context.CallerLineNumber,
                CallerMemberName = context.CallerMemberName,
                CallingAssembly = context.CallingAssembly,
                Client = context.Client,
                ContentAsString = contentAsString,
                XmlContent = xmlContent,
                ContentAsStringParameterized = resolvedParametersJsonString,
                Current = currentResult,
                CurrentObject = currentResult,
                CurrentResult = currentResult,
                CurrentResultParameterName = context.CurrentResultParameterName,
                DifferenceFunc = context.DifferenceFunc,
                DifferenceFilter = context.DifferenceFilter,
                ExpectedType = context.ExpectedType,
                ExpectedObjectAsJson = context.ExpectedObjectAsJson,
                ExpectedResultFile = context.ExpectedResultFile,
                ExpectedResultParameterName = context.ExpectedResultParameterName,
                HttpMethod = context.HttpMethod,
                IgnoreResponse = context.IgnoreResponse,
                HttpResponseMessage = httpResponseMessage,
                HttpStatusCode = httpResponseMessage.StatusCode,
                IsExpectedStatusCode = isExpectedStatusCode,
                IsSuccessStatusCode = context.IsSuccessStatusCode,
                OrderFunc = context.OrderFunc,
                Parameters = context.Parameters,
                PayloadAsJson = context.PayloadAsJson,
                PayloadFile = context.PayloadFile,
                PayloadParameterName = context.PayloadParameterName,
                ResolvedExpectedJson = context.ResolvedExpectedJson,
                ResolvedPayload = context.ResolvedPayload,
                ShowTokenInCurl = context.ShowTokenInCurl,
                TypeIsPrimitiveType = targetIsPrimitiveType,
                Url = context.Url,
                WriteResponse = context.WriteResponse,
                SkipEndpointValidation = context.SkipEndpointValidation,
                ExpectedHttpStatusCode = context.ExpectedHttpStatusCode,
                FailureType = HttpAssertionFailureType.None,
                ExpectedStatusCode = (int?)context.ExpectedHttpStatusCode,
                ActualStatusCode = null,
                Expected = context.Expected,
                IsEmptyAnonymousObjectForCodeGeneration = context.IsEmptyAnonymousObjectForCodeGeneration
            };

            // From here on the response is known - every error message may show it.
            reporter.Context = responseContext;

            // Delegate to pipeline - steps only validate, never modify the result
            // The pipeline will catch status code mismatches and other issues BEFORE we check deserialization
            // Pipeline returns context.CurrentResult (the original deserialized response)
            var result = httpAssertionPipeline.Execute(responseContext);

            // If deserialization failed but we got past the pipeline, throw now with full context
            // This should only happen if status code was correct but JSON structure was wrong
            if (deserializationFailed)
            {
                throw new JsonSerializationContextException(responseContext);
            }

            return result;
        }

        /// <summary>
        /// Converts an XML body (by the response Content-Type, never by guessing) into json. The body is
        /// shaped by TResult only when the status code is the expected one - an unexpected error body has
        /// nothing to do with TResult and is converted without a type. A body that is no well-formed XML
        /// stays as it is; ContentFormatValidationStep then reports it.
        /// </summary>
        private string ConvertXmlBody<TResult>(System.Net.Http.HttpResponseMessage httpResponseMessage,
                                               string contentAsString,
                                               HttpAssertContext<TResult> context)
        {
            if (contentAsString.IsNullOrWhiteSpace() ||
                Serializer.Xml.XmlMediaType.IsXml(httpResponseMessage.Content.Headers.ContentType?.ToString()).IsFalse())
            {
                return contentAsString;
            }

            var statusMatches = context.ExpectedHttpStatusCode.HasValue
                                    ? httpResponseMessage.StatusCode == context.ExpectedHttpStatusCode.Value
                                    : httpResponseMessage.IsSuccessStatusCode == context.IsSuccessStatusCode;

            var bodyType = statusMatches ? typeof(TResult) : typeof(object);

            try
            {
                return Serializer.Xml.XmlToJsonConverter.Convert(contentAsString, bodyType, jsonSerializerOptions);
            }
            catch (System.Xml.XmlException)
            {
                return contentAsString;
            }
        }

        /// <summary>The body as the api wrote it, when it is well-formed XML (by the response Content-Type).</summary>
        private static string? XmlContentOf(System.Net.Http.HttpResponseMessage httpResponseMessage,
                                            string contentAsString)
        {
            if (contentAsString.IsNullOrWhiteSpace() ||
                Serializer.Xml.XmlMediaType.IsXml(httpResponseMessage.Content.Headers.ContentType?.ToString()).IsFalse())
            {
                return null;
            }

            try
            {
                _ = System.Xml.Linq.XDocument.Parse(contentAsString);

                return contentAsString;
            }
            catch (System.Xml.XmlException)
            {
                return null;
            }
        }

        private HttpAssertContext<TResult> ConvertXmlSnapshot<TResult>(HttpAssertContext<TResult> context)
        {
            var file = context.ExpectedResultFile;

            if (file.IsNull() ||
                file.Resolved.IsFalse() ||
                Serializer.Xml.ContentFormats.OfFileName(file.EmbeddedFileName) != Serializer.Xml.ContentFormat.Xml)
            {
                return context;
            }

            // The parameters are resolved on the XML text - a typed element like <Id>$Id$</Id> only converts after.
            var xml = context.ResolvedExpectedJson;

            if (xml.IsNullOrWhiteSpace() || xml.Contains("IgnoreResponse", StringComparison.Ordinal))
            {
                return context;
            }

            var json = Serializer.Xml.XmlToJsonConverter.Convert(xml, typeof(TResult), jsonSerializerOptions);

            return context with
            {
                ExpectedResultFile = file with { Content = json },
                ResolvedExpectedJson = json
            };
        }

        private void EnsureReferencedFilesAreParseable<TResult>(HttpAssertContext<TResult> context)
        {
            snapshotReferenceGuard.EnsureParseable(context.PayloadFile, context.ResolvedPayload, isPayload: true);
            snapshotReferenceGuard.EnsureParseable(context.ExpectedResultFile, context.ResolvedExpectedJson, isPayload: false);
        }

        private void EnsureReferencedFilesExist<TResult>(HttpAssertContext<TResult> context)
        {
            snapshotReferenceGuard.EnsurePayloadExists(context.PayloadFile,
                                                       context.PayloadAsJson ?? string.Empty,
                                                       context.PayloadParameterName,
                                                       context.CallingAssembly);

            snapshotReferenceGuard.EnsureSnapshotExists(context.ExpectedResultFile,
                                                        context.ExpectedObjectAsJson,
                                                        context.ExpectedResultParameterName,
                                                        context.CallingAssembly,
                                                        writeResponseService.ShouldWriteResponse(context.WriteResponse, context.CallingAssembly));
        }
    }
}