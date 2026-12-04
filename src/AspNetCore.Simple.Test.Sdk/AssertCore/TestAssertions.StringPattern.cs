using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>Matches</c>.</summary>
        internal void Matches(string? text,
                              string pattern,
                              string because,
                              string fix,
                              RegexOptions options,
                              string textName,
                              string callerFilePath,
                              string callerMemberName,
                              int callerLineNumber,
                              Assembly callingAssembly)
        {
            if (text is not null && Regex.IsMatch(text, pattern, options))
            {
                return;
            }

            var output = BuildPatternMatchOutput(expectMatch: true,
                                                 text: text,
                                                 pattern: pattern,
                                                 options: options,
                                                 textName: textName,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>DoesNotMatch</c>.</summary>
        internal void DoesNotMatch(string? text,
                                   string pattern,
                                   string because,
                                   string fix,
                                   RegexOptions options,
                                   string textName,
                                   string callerFilePath,
                                   string callerMemberName,
                                   int callerLineNumber,
                                   Assembly callingAssembly)
        {
            if (text is null || !Regex.IsMatch(text, pattern, options))
            {
                return;
            }

            var output = BuildPatternMatchOutput(expectMatch: false,
                                                 text: text,
                                                 pattern: pattern,
                                                 options: options,
                                                 textName: textName,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building pattern match assertion output
        private static string BuildPatternMatchOutput(bool expectMatch,
                                                      string? text,
                                                      string pattern,
                                                      RegexOptions options,
                                                      string textName,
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
            var title = expectMatch
                            ? "PATTERN MISMATCH - EXPECTED MATCH"
                            : "PATTERN MATCH - EXPECTED NO MATCH";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = expectMatch
                              ? "Expected text to match the regular expression pattern but it did not match."
                              : "Expected text to NOT match the regular expression pattern but it matched.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-15} : {textName}");
            sb.AppendLine($"{"Text",-15} : {text ?? "(null)"}");
            sb.AppendLine($"{"Pattern",-15} : {pattern}");
            sb.AppendLine($"{"Options",-15} : {options}");

            if (text is not null)
            {
                var match = Regex.Match(text, pattern, options);
                sb.AppendLine($"{"Matches",-15} : {match.Success}");

                if (match.Success && !expectMatch)
                {
                    sb.AppendLine($"{"Match Value",-15} : {match.Value}");
                    sb.AppendLine($"{"Match Index",-15} : {match.Index}");
                }
            }

            sb.AppendLine($"{"Expected",-15} : {(expectMatch ? "Match" : "No Match")}");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = expectMatch
                                        ? new[]
                                          {
                                              $"Verify that '{textName}' contains the expected format or structure", $"Review the regex pattern '{pattern}' to ensure it matches the expected format", "Check if the text needs preprocessing (trimming, normalization, etc.)",
                                              "Test the pattern at regex101.com to validate it works as expected"
                                          }
                                        : new[] { $"Ensure '{textName}' does not contain the pattern '{pattern}'", "Review the regex pattern to ensure it correctly identifies invalid input", $"Verify that validation logic properly sanitizes '{textName}'" };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
