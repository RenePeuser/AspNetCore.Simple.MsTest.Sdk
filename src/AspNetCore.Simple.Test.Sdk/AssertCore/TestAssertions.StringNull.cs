using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsNullOrWhiteSpace</c>.</summary>
        internal void IsNullOrWhiteSpace(string? value,
                                        string because,
                                        string fix,
                                        string valueName,
                                        string callerFilePath,
                                        string callerMemberName,
                                        int callerLineNumber,
                                        Assembly callingAssembly)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            var output = BuildStringNullEmptyOutput(checkType: StringNullCheckType.IsNullOrWhiteSpace,
                                                    expectNullOrEmpty: true,
                                                    valueName: valueName,
                                                    actualValue: value,
                                                    because: because,
                                                    fix: fix,
                                                    callerFilePath: callerFilePath,
                                                    callerMemberName: callerMemberName,
                                                    callerLineNumber: callerLineNumber,
                                                    callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsNullOrEmpty</c>.</summary>
        internal void IsNullOrEmpty(string? value,
                                    string because,
                                    string fix,
                                    string valueName,
                                    string callerFilePath,
                                    string callerMemberName,
                                    int callerLineNumber,
                                    Assembly callingAssembly)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            var output = TestAssertions.BuildStringNullEmptyOutput(checkType: TestAssertions.StringNullCheckType.IsNullOrEmpty,
                                                    expectNullOrEmpty: true,
                                                    valueName: valueName,
                                                    actualValue: value,
                                                    because: because,
                                                    fix: fix,
                                                    callerFilePath: callerFilePath,
                                                    callerMemberName: callerMemberName,
                                                    callerLineNumber: callerLineNumber,
                                                    callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsNotNullOrEmpty</c>.</summary>
        internal void IsNotNullOrEmpty(string? value,
                                       string because,
                                       string fix,
                                       string valueName,
                                       string callerFilePath,
                                       string callerMemberName,
                                       int callerLineNumber,
                                       Assembly callingAssembly)
        {
            if (!string.IsNullOrEmpty(value))
            {
                return;
            }

            var output = TestAssertions.BuildStringNullEmptyOutput(checkType: TestAssertions.StringNullCheckType.IsNullOrEmpty,
                                                    expectNullOrEmpty: false,
                                                    valueName: valueName,
                                                    actualValue: value,
                                                    because: because,
                                                    fix: fix,
                                                    callerFilePath: callerFilePath,
                                                    callerMemberName: callerMemberName,
                                                    callerLineNumber: callerLineNumber,
                                                    callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsNotNullOrWhiteSpace</c>.</summary>
        internal void IsNotNullOrWhiteSpace(string? value,
                                            string because,
                                            string fix,
                                            string valueName,
                                            string callerFilePath,
                                            string callerMemberName,
                                            int callerLineNumber,
                                            Assembly callingAssembly)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            var output = TestAssertions.BuildStringNullEmptyOutput(checkType: TestAssertions.StringNullCheckType.IsNullOrWhiteSpace,
                                                    expectNullOrEmpty: false,
                                                    valueName: valueName,
                                                    actualValue: value,
                                                    because: because,
                                                    fix: fix,
                                                    callerFilePath: callerFilePath,
                                                    callerMemberName: callerMemberName,
                                                    callerLineNumber: callerLineNumber,
                                                    callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building string null/empty assertion output
        internal static string BuildStringNullEmptyOutput(StringNullCheckType checkType,
                                                         bool expectNullOrEmpty,
                                                         string valueName,
                                                         string? actualValue,
                                                         string because,
                                                         string fix,
                                                         string callerFilePath,
                                                         string callerMemberName,
                                                         int callerLineNumber,
                                                         Assembly callingAssembly)
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Determine check type labels
            var checkTypeName = checkType == StringNullCheckType.IsNullOrEmpty
                                    ? "null or empty"
                                    : "null or whitespace";

            var checkTypeNameUpper = checkType == StringNullCheckType.IsNullOrEmpty
                                         ? "NULL OR EMPTY"
                                         : "NULL OR WHITESPACE";

            // Header
            var title = expectNullOrEmpty
                            ? $"STRING CHECK FAILED - EXPECTED {checkTypeNameUpper}"
                            : $"STRING CHECK FAILED - EXPECTED NON-{checkTypeNameUpper}";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = expectNullOrEmpty
                              ? $"Expected string to be {checkTypeName} but it contains content."
                              : $"Expected string to have content but it was {checkTypeName}.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {valueName}");
            sb.AppendLine($"{"Type",-10} : string");

            // Format actual value with visual indicators
            string displayValue;

            if (actualValue is null)
            {
                displayValue = "null";
            }
            else if (actualValue.Length == 0)
            {
                displayValue = "\"\" (empty string)";
            }
            else if (string.IsNullOrWhiteSpace(actualValue))
            {
                displayValue = $"\"{actualValue}\" (whitespace only, length: {actualValue.Length})";
            }
            else
            {
                displayValue = actualValue.Length > 50
                                   ? $"\"{actualValue[..50]}...\" (length: {actualValue.Length})"
                                   : $"\"{actualValue}\" (length: {actualValue.Length})";
            }

            sb.AppendLine($"{"Value",-10} : {displayValue}");
            sb.AppendLine($"{"Expected",-10} : {(expectNullOrEmpty ? checkTypeNameUpper : $"Non-{checkTypeName} string with content")}");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            string[] additionalOptions;

            if (expectNullOrEmpty)
            {
                // Expected null/empty but got content
                additionalOptions = checkType == StringNullCheckType.IsNullOrEmpty
                                        ? new[] { $"Ensure the code that sets '{valueName}' returns null or empty string for this scenario", $"Review the logic that populates '{valueName}' - it may be receiving unexpected data", $"Check if '{valueName}' needs to be cleared or reset before this assertion" }
                                        : new[] { $"Ensure the code that sets '{valueName}' returns null or whitespace for this scenario", $"Review the logic that populates '{valueName}' - it may be receiving unexpected content", $"Check if '{valueName}' needs to be trimmed or cleared before this assertion" };
            }
            else
            {
                // Expected content but got null/empty
                if (actualValue is null)
                {
                    additionalOptions = new[]
                                        {
                                            $"Verify that '{valueName}' is properly initialized before this assertion", $"Check for null returns in methods that populate '{valueName}'", $"Add null checks or default values in the code under test",
                                            $"Review the data source for '{valueName}' - it may not be providing expected values"
                                        };
                }
                else if (actualValue.Length == 0)
                {
                    additionalOptions = new[]
                                        {
                                            $"Verify that '{valueName}' is populated with actual content", $"Check the data source for '{valueName}' - it may be returning empty strings", $"Review the logic that sets '{valueName}' to ensure it receives valid data",
                                            $"Add validation to prevent empty strings from being assigned to '{valueName}'"
                                        };
                }
                else
                {
                    // Whitespace only
                    additionalOptions = new[]
                                        {
                                            $"Verify that '{valueName}' contains actual content, not just whitespace", $"Check the data source for '{valueName}' - it may be returning whitespace-only strings", $"Add .Trim() validation to ensure '{valueName}' has meaningful content",
                                            $"Review input validation for '{valueName}' to reject whitespace-only values"
                                        };
                }
            }

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Which of the two string checks reports - they share one report.
        internal enum StringNullCheckType
        {
            IsNullOrEmpty,

            IsNullOrWhiteSpace
        }
    }
}
