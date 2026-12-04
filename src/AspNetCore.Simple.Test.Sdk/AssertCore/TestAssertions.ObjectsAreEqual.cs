using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.CompilerServices;
using AspNetCore.Simple.Test.Sdk.Helpers;
using AspNetCore.Simple.Test.Sdk.Validation;
using Extensions.Pack;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>ObjectsAreEqual</c> with every input given explicitly.</summary>
        internal void ObjectsAreEqual<T>(T? expectedObject,
                                              T? currentObject,
                                              Func<T?, T?> comparisonFunc,
                                              string title,
                                              Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                              string curl,
                                              (string Key, object? Value)[] parameters,
                                              Assembly callingAssembly,
                                              Predicate<Difference>? differenceFilter,
                                              bool writeResponse,
                                              string expectedResultParameterName,
                                              string currentResultParameterName,
                                              string callerFilePath,
                                              string callerMemberName,
                                              int callerLineNumber)
        {
            // Optimization: Pass the expected object directly to avoid unnecessary serialize → deserialize → serialize cycles
            // Only serialize to JSON for string types (which need string representation)
            var expectedObjectAsJson = typeof(T) == typeof(string)
                                           ? expectedObject?.ToString() ?? string.Empty
                                           : string.Empty;

            // For embedded file resolution (used in FromFile overloads)
            var expectedFile = HttpClientAssertExtensions.GetService<IEmbeddedFileLocalizer>(callingAssembly).LocalizeResponseFile(expectedObjectAsJson, callerFilePath, callingAssembly);

            // Resolve parameters (no-op if expectedObjectAsJson is empty)
            var resolvedExpectedJson = HttpClientAssertExtensions.GetService<IParameterReplacer>(callingAssembly).ResolveParameters(expectedFile.Content, parameters);

            var targetIsPrimitiveType = typeof(T).IsPrimitive || typeof(T).EqualsTo(typeof(string));

            // Create context with the expected object directly - avoids serialization roundtrip
            var context = new ObjectAssertContext<T>
            {
                CallerFilePath = callerFilePath,
                CallerLineNumber = callerLineNumber,
                CallerMemberName = callerMemberName,
                CallingAssembly = callingAssembly,
                Current = currentObject,
                CurrentObject = currentObject,
                CurrentResultParameterName = currentResultParameterName,
                DifferenceFunc = differenceFunc,
                DifferenceFilter = differenceFilter ?? (static _ => true),
                Expected = expectedObject, // Direct object reference - no serialization needed
                ExpectedType = typeof(T),
                ExpectedObjectAsJson = expectedObjectAsJson,
                ExpectedResultFile = expectedFile,
                ExpectedResultParameterName = expectedResultParameterName,
                OrderFunc = comparisonFunc,
                Parameters = parameters,
                ResolvedExpectedJson = resolvedExpectedJson,
                TypeIsPrimitiveType = targetIsPrimitiveType,
                WriteResponse = writeResponse,
            };

            ObjectsAreEqual(context);
        }

        /// <summary>Neutral logic of <c>ObjectsAreEqual</c> with the expected side given as json or snapshot file.</summary>
        internal void ObjectsAreEqualToJson<T>(string expectedObjectAsJson,
                                                    T currentObject,
                                                    Func<T?, T?> orderFunc,
                                                    string title,
                                                    Assembly callingAssembly,
                                                    Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                    string curl,
                                                    (string Key, object? Value)[] parameters,
                                                    Predicate<Difference>? differenceFilter,
                                                    bool writeResponse,
                                                    string expectedResultParameterName,
                                                    string currentResultParameterName,
                                                    string callerFilePath,
                                                    string callerMemberName,
                                                    int callerLineNumber)
        {
            // Resolve embedded files once here - this avoids duplicate resolution later in the pipeline
            var expectedFile = HttpClientAssertExtensions.GetService<IEmbeddedFileLocalizer>(callingAssembly).LocalizeResponseFile(expectedObjectAsJson, callerFilePath, callingAssembly);

            // Resolve parameters in expected JSON once here - ready-to-use for comparison
            var resolvedExpectedJson = HttpClientAssertExtensions.GetService<IParameterReplacer>(callingAssembly).ResolveParameters(expectedFile.Content, parameters);

            var targetIsPrimitiveType = typeof(T).IsPrimitive || typeof(T).EqualsTo(typeof(string));

            // For string types, parse the JSON to get the expected value
            T? expectedValue = default;

            if (typeof(T) == typeof(string) && !string.IsNullOrEmpty(resolvedExpectedJson))
            {
                try
                {
                    expectedValue = (T?)(object?)System.Text.Json.JsonSerializer.Deserialize<string>(resolvedExpectedJson);
                }
#pragma warning disable CA1031 // Do not catch general exception types
                catch (System.Text.Json.JsonException)
#pragma warning restore CA1031
                {
                    // If parsing fails, keep default
                }
            }

            // Create context with preprocessed data - no further logic needed in AssertService
            var context = new ObjectAssertContext<T>
            {
                CallerFilePath = callerFilePath,
                CallerLineNumber = callerLineNumber,
                CallerMemberName = callerMemberName,
                CallingAssembly = callingAssembly,
                Current = currentObject,
                CurrentObject = currentObject,
                CurrentResultParameterName = currentResultParameterName,
                DifferenceFunc = differenceFunc,
                DifferenceFilter = differenceFilter ?? (static _ => true),
                ExpectedType = typeof(T),
                ExpectedObjectAsJson = expectedObjectAsJson,
                ExpectedResultFile = expectedFile,
                ExpectedResultParameterName = expectedResultParameterName,
                OrderFunc = orderFunc,
                Parameters = parameters,
                ResolvedExpectedJson = resolvedExpectedJson,
                TypeIsPrimitiveType = targetIsPrimitiveType,
                WriteResponse = writeResponse,
                Expected = expectedValue,
            };

            ObjectsAreEqual(context);
        }

        /// <summary>Neutral logic of <c>ObjectsAreEqual</c> for a complete context.</summary>
        internal void ObjectsAreEqual<T>(ObjectAssertContext<T> context)
        {
            try
            {
                // A snapshot reference that resolved to nothing must never travel further:
                // EmbeddedFileInfo.Content then still holds the file NAME, and the downstream lookup
                // matches manifest names by substring - "Persons.json" binds to "GetAllPersons.json"
                // and the test goes green against a foreign snapshot. The http route has guarded this
                // for a while; this route did not, which left the protection half armed.
                EnsureSnapshotReferenceIsUsable(context);

                ObjectsAreEqualInternal(PrepareForRecording(context));
            }
            catch (Exception exception) when (Failure.IsFailure(exception))
            {
                // If assert failed, that's expected - rethrow
                throw;
            }
#pragma warning disable CA1031
            catch (Exception exception)
#pragma warning restore CA1031
            {
                // GLOBAL EXCEPTION HANDLER FOR OBJECT ASSERTIONS
                // The handlers are shared with the http route - a missing or broken snapshot reads the
                // same no matter which assert found it. Only the generic fallback differs, because
                // there is no request and no response to print here.
                var errorHandlingStrategy = HttpClientAssertExtensions.GetService<ITestErrorHandlingStrategy>(context.CallingAssembly);

                var errorOutput = errorHandlingStrategy.HandleAsync(context, exception)
                                                       .GetAwaiter()
                                                       .GetResult();

                Failure.Fail(errorOutput.IsNullOrWhiteSpace()
                                     ? BuildObjectAssertionError(context, exception)
                                     : errorOutput);

                throw; // Never reached, but required for compiler
            }
        }

        internal static void EnsureSnapshotReferenceIsUsable<T>(ObjectAssertContext<T> context)
        {
            HttpClientAssertExtensions.GetService<ISnapshotReferenceGuard>(context.CallingAssembly).EnsureSnapshotExists(context.ExpectedResultFile,
                                                        context.ExpectedObjectAsJson,
                                                        context.ExpectedResultParameterName,
                                                        context.CallingAssembly,
                                                        HttpClientAssertExtensions.GetService<IWriteResponseService>(context.CallingAssembly).ShouldWriteResponse(context.WriteResponse, context.CallingAssembly));

            // A file that exists but is not parseable json must say so. Otherwise the shape checks look
            // at the first character only and report a structure mismatch for a plain syntax error.
            HttpClientAssertExtensions.GetService<ISnapshotReferenceGuard>(context.CallingAssembly).EnsureParseable(context.ExpectedResultFile,
                                                   context.ResolvedExpectedJson,
                                                   isPayload: false);
        }

        /// <summary>
        /// Turns an assert against a snapshot that does not exist yet into a recording.
        ///
        /// The writer sits behind the comparison, and for an unresolved reference
        /// <see cref="IObjectAssertContext.ResolvedExpectedJson"/> still holds the file NAME - so the
        /// comparison threw ("could not deserialize your json string into expected type") long before
        /// the writer could create anything. Recording the current object is what write response means
        /// for a snapshot that is about to be created; the http route does the same thing one layer up.
        /// </summary>
        internal static ObjectAssertContext<T> PrepareForRecording<T>(ObjectAssertContext<T> context)
        {
            if (context.ExpectedResultFile.Resolved ||
                HttpClientAssertExtensions.GetService<IWriteResponseService>(context.CallingAssembly).ShouldWriteResponse(context).IsFalse())
            {
                return context;
            }

            return context with
            {
                Expected = context.OrderFunc.IsNull() ? context.Current : context.OrderFunc(context.Current),
                ResolvedExpectedJson = null
            };
        }

        internal static void ObjectsAreEqualInternal<T>(ObjectAssertContext<T> context)
        {
            HttpClientAssertExtensions.GetService<IAssertService>(context.CallingAssembly).ObjectsAreEqual(context);
        }

        /// <summary>
        /// Builds a formatted error message for unexpected exceptions in object assertions.
        /// Simpler than HTTP assertions since we don't have HTTP context.
        /// </summary>
        internal static string BuildObjectAssertionError<T>(ObjectAssertContext<T> context,
                                                           Exception exception)
        {
            var sb = new System.Text.StringBuilder();
            var textDecorator = HttpClientAssertExtensions.GetService<ITextDecorator>(context.CallingAssembly);

            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine(textDecorator.Error("══════════════════════════════════════════════════════════════"));
            sb.AppendLine(textDecorator.Error(OutputSymbol.Failure, "UNEXPECTED ASSERTION ERROR"));
            sb.AppendLine(textDecorator.Error("══════════════════════════════════════════════════════════════"));
            sb.AppendLine();

            // Test Information
            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Information, "Test Information"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();
            var projectName = context.CallingAssembly.GetName().Name ?? "Unknown";
            var fullClassName = HttpClientAssertExtensions.GetService<ITestClassNameResolver>(context.CallingAssembly).Resolve(context.CallerFilePath, projectName);
            sb.AppendLine($"{"Project",-10} : {projectName}");
            sb.AppendLine($"{"Class",-10} : {fullClassName}");
            sb.AppendLine($"{"Method",-10} : {context.CallerMemberName}");
            sb.AppendLine($"{"Line",-10} : {context.CallerLineNumber}");
            sb.AppendLine();

            // Assert Information
            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Search, "Assert Details"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();
            sb.AppendLine($"{"Type",-10} : {typeof(T).Name}");
            sb.AppendLine($"{"Expected",-10} : {context.ExpectedResultParameterName}");
            sb.AppendLine($"{"Current",-10} : {context.CurrentResultParameterName}");

            // If this is a TestSdkProblemDetailsException, extract additional details
            if (exception is TestSdkProblemDetailsException sdkException && sdkException.ProblemDetails?.Extensions != null)
            {
                // Extract target type if available
                if (sdkException.ProblemDetails.Extensions.TryGetValue("type", out var targetType) && targetType != null)
                {
                    sb.AppendLine($"{"TargetType",-10} : {targetType}");
                }

                if (sdkException.ProblemDetails.Extensions.TryGetValue("typeFullName", out var targetTypeFullName) && targetTypeFullName != null)
                {
                    sb.AppendLine($"{"FullName",-10} : {targetTypeFullName}");
                }

                // Extract JSON string if available
                if (sdkException.ProblemDetails.Extensions.TryGetValue("jsonString", out var jsonString) && jsonString != null)
                {
                    sb.AppendLine();
                    sb.AppendLine($"{"JSON",-10} :");
                    sb.AppendLine(jsonString.ToString());
                }
            }

            sb.AppendLine();

            // Exception Details
            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Warning, "Exception Details"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();
            sb.AppendLine($"{"Type",-10} : {exception.GetType().FullName}");
            sb.AppendLine($"{"Message",-10} : {exception.Message}");

            if (exception.InnerException != null)
            {
                sb.AppendLine();
                sb.AppendLine("Inner Exception:");
                sb.AppendLine($"{"Type",-10} : {exception.InnerException.GetType().FullName}");
                sb.AppendLine($"{"Message",-10} : {exception.InnerException.Message}");
            }

            if (!string.IsNullOrWhiteSpace(exception.StackTrace))
            {
                sb.AppendLine();
                sb.AppendLine("Stack Trace:");
                sb.AppendLine(exception.StackTrace);
            }

            sb.AppendLine();

            // Explanation
            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Hint, "What This Means"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();
            sb.AppendLine("An unexpected error occurred during object comparison. This could indicate:");
            sb.AppendLine();
            sb.AppendLine("  • A bug in the Test SDK assertion logic");
            sb.AppendLine("  • Serialization/deserialization issues");
            sb.AppendLine("  • Invalid object structure");
            sb.AppendLine("  • Type mismatch between expected and actual objects");
            sb.AppendLine();
            sb.AppendLine("If this appears to be a Test SDK bug, please report it with the");
            sb.AppendLine("exception details and stack trace shown above.");
            sb.AppendLine();
            sb.AppendLine("══════════════════════════════════════════════════════════════");

            return sb.ToString();
        }
    }
}
