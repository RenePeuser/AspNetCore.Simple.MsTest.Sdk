using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsGreaterThan</c>.</summary>
        internal void IsGreaterThan<T>(T value,
                                       T threshold,
                                       string because,
                                       string fix,
                                       string valueName,
                                       string callerFilePath,
                                       string callerMemberName,
                                       int callerLineNumber,
                                       Assembly callingAssembly) where T : IComparable<T>
        {
            if (value.CompareTo(threshold) > 0)
            {
                return;
            }

            var output = BuildNumericComparisonOutput(comparisonType: "GREATER THAN",
                                               comparisonSymbol: ">",
                                               value: value,
                                               threshold: threshold,
                                               valueName: valueName,
                                               because: because,
                                               fix: fix,
                                               callerFilePath: callerFilePath,
                                               callerMemberName: callerMemberName,
                                               callerLineNumber: callerLineNumber,
                                               callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsGreaterThanOrEqual</c>.</summary>
        internal void IsGreaterThanOrEqual<T>(T value,
                                              T threshold,
                                              string because,
                                              string fix,
                                              string valueName,
                                              string callerFilePath,
                                              string callerMemberName,
                                              int callerLineNumber,
                                              Assembly callingAssembly) where T : IComparable<T>
        {
            if (value.CompareTo(threshold) >= 0)
            {
                return;
            }

            var output = BuildNumericComparisonOutput(comparisonType: "GREATER THAN OR EQUAL",
                                               comparisonSymbol: ">=",
                                               value: value,
                                               threshold: threshold,
                                               valueName: valueName,
                                               because: because,
                                               fix: fix,
                                               callerFilePath: callerFilePath,
                                               callerMemberName: callerMemberName,
                                               callerLineNumber: callerLineNumber,
                                               callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsLessThan</c>.</summary>
        internal void IsLessThan<T>(T value,
                                    T threshold,
                                    string because,
                                    string fix,
                                    string valueName,
                                    string callerFilePath,
                                    string callerMemberName,
                                    int callerLineNumber,
                                    Assembly callingAssembly) where T : IComparable<T>
        {
            if (value.CompareTo(threshold) < 0)
            {
                return;
            }

            var output = BuildNumericComparisonOutput(comparisonType: "LESS THAN",
                                               comparisonSymbol: "<",
                                               value: value,
                                               threshold: threshold,
                                               valueName: valueName,
                                               because: because,
                                               fix: fix,
                                               callerFilePath: callerFilePath,
                                               callerMemberName: callerMemberName,
                                               callerLineNumber: callerLineNumber,
                                               callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsLessThanOrEqual</c>.</summary>
        internal void IsLessThanOrEqual<T>(T value,
                                           T threshold,
                                           string because,
                                           string fix,
                                           string valueName,
                                           string callerFilePath,
                                           string callerMemberName,
                                           int callerLineNumber,
                                           Assembly callingAssembly) where T : IComparable<T>
        {
            if (value.CompareTo(threshold) <= 0)
            {
                return;
            }

            var output = BuildNumericComparisonOutput(comparisonType: "LESS THAN OR EQUAL",
                                               comparisonSymbol: "<=",
                                               value: value,
                                               threshold: threshold,
                                               valueName: valueName,
                                               because: because,
                                               fix: fix,
                                               callerFilePath: callerFilePath,
                                               callerMemberName: callerMemberName,
                                               callerLineNumber: callerLineNumber,
                                               callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building comparison assertion output
        private static string BuildNumericComparisonOutput<T>(string comparisonType,
                                                       string comparisonSymbol,
                                                       T value,
                                                       T threshold,
                                                       string valueName,
                                                       string because,
                                                       string fix,
                                                       string callerFilePath,
                                                       string callerMemberName,
                                                       int callerLineNumber,
                                                       Assembly callingAssembly) where T : IComparable<T>
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Header
            var title = $"COMPARISON FAILED - EXPECTED {comparisonType}";
            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = $"Expected value to be {comparisonType.ToLowerInvariant()} threshold but comparison failed.";
            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {valueName}");
            sb.AppendLine($"{"Type",-10} : {typeof(T).Name}");
            sb.AppendLine($"{"Actual",-10} : {value?.ToString() ?? "null"}");
            sb.AppendLine($"{"Threshold",-10} : {threshold?.ToString() ?? "null"}");
            sb.AppendLine($"{"Expected",-10} : {valueName} {comparisonSymbol} {threshold}");
            sb.AppendLine($"{"Result",-10} : Failed ({value} is not {comparisonSymbol} {threshold})");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = new[]
                                    {
                                        $"Verify that '{valueName}' is calculated correctly to meet the condition", $"Check if the threshold value '{threshold}' is appropriate for this scenario", $"Review the logic that produces '{valueName}' to ensure it satisfies {valueName} {comparisonSymbol} {threshold}",
                                        "Consider boundary conditions and edge cases in the code under test"
                                    };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
