using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>HasLength</c>.</summary>
        internal void HasLength(string? text,
                                int expectedLength,
                                string because,
                                string fix,
                                string textName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly)
        {
            var actualLength = text?.Length ?? 0;

            if (actualLength == expectedLength)
            {
                return;
            }

            var output = BuildStringLengthOutput(textName: textName,
                                                 text: text,
                                                 actualLength: actualLength,
                                                 expectedLength: expectedLength,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>HasLengthInRange</c>.</summary>
        internal void HasLengthInRange(string? text,
                                       int minLength,
                                       int maxLength,
                                       string because,
                                       string fix,
                                       string textName,
                                       string callerFilePath,
                                       string callerMemberName,
                                       int callerLineNumber,
                                       Assembly callingAssembly)
        {
            var actualLength = text?.Length ?? 0;

            if (actualLength >= minLength && actualLength <= maxLength)
            {
                return;
            }

            var output = BuildStringLengthRangeOutput(textName: textName,
                                                      text: text,
                                                      actualLength: actualLength,
                                                      minLength: minLength,
                                                      maxLength: maxLength,
                                                      because: because,
                                                      fix: fix,
                                                      callerFilePath: callerFilePath,
                                                      callerMemberName: callerMemberName,
                                                      callerLineNumber: callerLineNumber,
                                                      callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building string length assertion output
        private static string BuildStringLengthOutput(string textName,
                                                      string? text,
                                                      int actualLength,
                                                      int expectedLength,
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
            var title = "STRING LENGTH MISMATCH";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = $"Expected string to have length {expectedLength} but actual length is {actualLength}.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-15} : {textName}");
            sb.AppendLine($"{"Actual Length",-15} : {actualLength}");
            sb.AppendLine($"{"Expected Length",-15} : {expectedLength}");
            sb.AppendLine($"{"Difference",-15} : {actualLength - expectedLength} characters");

            if (text is null)
            {
                sb.AppendLine($"{"Value",-15} : null");
            }
            else if (text.Length == 0)
            {
                sb.AppendLine($"{"Value",-15} : (empty string)");
            }
            else if (text.Length <= 100)
            {
                sb.AppendLine($"{"Value",-15} : \"{text}\"");
            }
            else
            {
#pragma warning disable CA1846 // Prefer AsSpan over Substring
                sb.AppendLine($"{"Value (first 100)",-15} : \"{text.Substring(0, 100)}...\"");
#pragma warning restore CA1846
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = actualLength < expectedLength
                                        ? new[] { $"Verify that '{textName}' is being populated with all expected data", $"Check if '{textName}' is being truncated or filtered before this assertion", $"Review string concatenation or formatting logic for '{textName}'" }
                                        : new[] { $"Verify that '{textName}' doesn't contain unexpected characters or padding", $"Check if '{textName}' has extra whitespace, newlines, or hidden characters", $"Review the source data for '{textName}' to ensure it matches expected format" };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Private helper for building string length range assertion output
        private static string BuildStringLengthRangeOutput(string textName,
                                                           string? text,
                                                           int actualLength,
                                                           int minLength,
                                                           int maxLength,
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
            var title = "STRING LENGTH OUT OF RANGE";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = $"Expected string length to be between {minLength} and {maxLength} (inclusive) but actual length is {actualLength}.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-15} : {textName}");
            sb.AppendLine($"{"Actual Length",-15} : {actualLength}");
            sb.AppendLine($"{"Min Length",-15} : {minLength}");
            sb.AppendLine($"{"Max Length",-15} : {maxLength}");

            if (actualLength < minLength)
            {
                sb.AppendLine($"{"Difference",-15} : {minLength - actualLength} characters too short");
            }
            else if (actualLength > maxLength)
            {
                sb.AppendLine($"{"Difference",-15} : {actualLength - maxLength} characters too long");
            }

            if (text is null)
            {
                sb.AppendLine($"{"Value",-15} : null");
            }
            else if (text.Length == 0)
            {
                sb.AppendLine($"{"Value",-15} : (empty string)");
            }
            else if (text.Length <= 100)
            {
                sb.AppendLine($"{"Value",-15} : \"{text}\"");
            }
            else
            {
#pragma warning disable CA1846 // Prefer AsSpan over Substring
                sb.AppendLine($"{"Value (first 100)",-15} : \"{text.Substring(0, 100)}...\"");
#pragma warning restore CA1846
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = actualLength < minLength
                                        ? new[] { $"Verify that '{textName}' contains all required content", $"Check if '{textName}' is being truncated or filtered before this assertion", $"Review the minimum length requirement ({minLength}) to ensure it is correct" }
                                        : new[] { $"Verify that '{textName}' doesn't contain excessive content or padding", $"Check if '{textName}' has duplicate data or unnecessary whitespace", $"Review the maximum length requirement ({maxLength}) to ensure it is correct" };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
