using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>Contains</c>.</summary>
        internal void Contains(string text,
                               string substring,
                               string because,
                               string fix,
                               StringComparison comparison,
                               string textName,
                               string callerFilePath,
                               string callerMemberName,
                               int callerLineNumber,
                               Assembly callingAssembly)
        {
            if (text?.Contains(substring, comparison) == true)
            {
                return;
            }

            var output = BuildStringContentOutput(expectContains: true,
                                                  textName: textName,
                                                  text: text,
                                                  substring: substring,
                                                  comparison: comparison,
                                                  because: because,
                                                  fix: fix,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber,
                                                  callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>DoesNotContain</c>.</summary>
        internal void DoesNotContain(string text,
                                     string substring,
                                     string because,
                                     string fix,
                                     StringComparison comparison,
                                     string textName,
                                     string callerFilePath,
                                     string callerMemberName,
                                     int callerLineNumber,
                                     Assembly callingAssembly)
        {
            if (text?.Contains(substring, comparison) == false || text is null)
            {
                return;
            }

            var output = BuildStringContentOutput(expectContains: false,
                                                  textName: textName,
                                                  text: text,
                                                  substring: substring,
                                                  comparison: comparison,
                                                  because: because,
                                                  fix: fix,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber,
                                                  callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>StartsWith</c>.</summary>
        internal void StartsWith(string text,
                                 string prefix,
                                 string because,
                                 string fix,
                                 StringComparison comparison,
                                 string textName,
                                 string callerFilePath,
                                 string callerMemberName,
                                 int callerLineNumber,
                                 Assembly callingAssembly)
        {
            if (text?.StartsWith(prefix, comparison) == true)
            {
                return;
            }

            var output = BuildStringPrefixSuffixOutput(checkType: "StartsWith",
                                                       textName: textName,
                                                       text: text,
                                                       expected: prefix,
                                                       comparison: comparison,
                                                       because: because,
                                                       fix: fix,
                                                       callerFilePath: callerFilePath,
                                                       callerMemberName: callerMemberName,
                                                       callerLineNumber: callerLineNumber,
                                                       callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>EndsWith</c>.</summary>
        internal void EndsWith(string text,
                               string suffix,
                               string because,
                               string fix,
                               StringComparison comparison,
                               string textName,
                               string callerFilePath,
                               string callerMemberName,
                               int callerLineNumber,
                               Assembly callingAssembly)
        {
            if (text?.EndsWith(suffix, comparison) == true)
            {
                return;
            }

            var output = BuildStringPrefixSuffixOutput(checkType: "EndsWith",
                                                       textName: textName,
                                                       text: text,
                                                       expected: suffix,
                                                       comparison: comparison,
                                                       because: because,
                                                       fix: fix,
                                                       callerFilePath: callerFilePath,
                                                       callerMemberName: callerMemberName,
                                                       callerLineNumber: callerLineNumber,
                                                       callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building Contains/DoesNotContain output
        private static string BuildStringContentOutput(bool expectContains,
                                                       string textName,
                                                       string? text,
                                                       string substring,
                                                       StringComparison comparison,
                                                       string because,
                                                       string fix,
                                                       string callerFilePath,
                                                       string callerMemberName,
                                                       int callerLineNumber,
                                                       Assembly callingAssembly)
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Header
            var title = expectContains
                            ? "STRING CONTENT - EXPECTED TO CONTAIN SUBSTRING"
                            : "STRING CONTENT - EXPECTED NOT TO CONTAIN SUBSTRING";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = expectContains
                              ? $"Expected string to contain substring but it was not found."
                              : $"Expected string to NOT contain substring but it was found.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-15} : {textName}");
            sb.AppendLine($"{"Text",-15} : {(text is null ? "null" : $"\"{text}\"")}");
            sb.AppendLine($"{"Substring",-15} : \"{substring}\"");
            sb.AppendLine($"{"Comparison",-15} : {comparison}");

            if (text != null)
            {
                var index = text.IndexOf(substring, comparison);
                sb.AppendLine($"{"Found At",-15} : {(index >= 0 ? $"Index {index}" : "Not found")}");
                sb.AppendLine($"{"Text Length",-15} : {text.Length}");
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = expectContains
                                        ? new[]
                                          {
                                              $"Verify that the code generating '{textName}' includes the expected substring \"{substring}\"", $"Check for typos or case sensitivity in the substring (currently using {comparison})", $"Ensure the string is fully populated before this assertion",
                                              $"Consider using a different StringComparison mode if case/culture matters"
                                          }
                                        : new[] { $"Ensure the code generating '{textName}' does not include \"{substring}\"", $"Review the string building logic to prevent this substring from appearing", $"Check if the substring check is case-sensitive (currently using {comparison})" };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Private helper for building StartsWith/EndsWith output
        private static string BuildStringPrefixSuffixOutput(string checkType,
                                                            string textName,
                                                            string? text,
                                                            string expected,
                                                            StringComparison comparison,
                                                            string because,
                                                            string fix,
                                                            string callerFilePath,
                                                            string callerMemberName,
                                                            int callerLineNumber,
                                                            Assembly callingAssembly)
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Header
            var title = checkType == "StartsWith"
                            ? "STRING PREFIX - EXPECTED TO START WITH"
                            : "STRING SUFFIX - EXPECTED TO END WITH";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var label = checkType == "StartsWith" ? "prefix" : "suffix";
            var problem = $"Expected string to {checkType.ToLowerInvariant()} the expected {label} but it did not.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-15} : {textName}");
            sb.AppendLine($"{"Text",-15} : {(text is null ? "null" : $"\"{text}\"")}");
            sb.AppendLine($"{"Expected",-15} : \"{expected}\" ({label})");
            sb.AppendLine($"{"Comparison",-15} : {comparison}");

            if (text != null)
            {
                sb.AppendLine($"{"Text Length",-15} : {text.Length}");
                sb.AppendLine($"{"Expected Length",-15} : {expected.Length}");

                if (checkType == "StartsWith" && text.Length > 0)
                {
                    var actualPrefix = text.Length >= expected.Length
                                           ? text[..expected.Length]
                                           : text;

                    sb.AppendLine($"{"Actual Prefix",-15} : \"{actualPrefix}\"");
                }
                else if (checkType == "EndsWith" && text.Length > 0)
                {
                    var actualSuffix = text.Length >= expected.Length
                                           ? text[^expected.Length..]
                                           : text;

                    sb.AppendLine($"{"Actual Suffix",-15} : \"{actualSuffix}\"");
                }
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = checkType == "StartsWith"
                                        ? new[]
                                          {
                                              $"Verify that '{textName}' is generated with the correct prefix \"{expected}\"", $"Check for leading whitespace or unexpected characters in '{textName}'", $"Ensure the string is not trimmed or modified before this assertion",
                                              $"Consider using a different StringComparison mode if case/culture matters (currently {comparison})"
                                          }
                                        : new[]
                                          {
                                              $"Verify that '{textName}' is generated with the correct suffix \"{expected}\"", $"Check for trailing whitespace or unexpected characters in '{textName}'", $"Ensure the string is not trimmed or modified before this assertion",
                                              $"Consider using a different StringComparison mode if case/culture matters (currently {comparison})"
                                          };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
