using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>AreEqual</c>.</summary>
        internal void AreEqual<T>(T expected,
                                        T actual,
                                        string because,
                                        string fix,
                                        string expectedName,
                                        string actualName,
                                        string callerFilePath,
                                        string callerMemberName,
                                        int callerLineNumber,
                                        Assembly callingAssembly)
        {
            // If both are collections (but not strings), use collection comparison logic
            if (expected is IEnumerable && actual is IEnumerable &&
                expected is not string && actual is not string)
            {
                // Try to compare as collections
                var expList = ((IEnumerable)expected).Cast<object?>().ToList();
                var actList = ((IEnumerable)actual).Cast<object?>().ToList();

                if (expList.Count == actList.Count && expList.SequenceEqual(actList))
                {
                    return;
                }

                // Fall through to error reporting
            }
            else if (Equals(expected, actual))
            {
                return;
            }

            var output = BuildEqualityOutput(expectEqual: true,
                                             expectedValue: expected,
                                             actualValue: actual,
                                             expectedName: expectedName,
                                             actualName: actualName,
                                             because: because,
                                             fix: fix,
                                             callerFilePath: callerFilePath,
                                             callerMemberName: callerMemberName,
                                             callerLineNumber: callerLineNumber,
                                             callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building equality assertion output
        internal static string BuildEqualityOutput<T>(bool expectEqual,
                                                     T expectedValue,
                                                     T actualValue,
                                                     string expectedName,
                                                     string actualName,
                                                     string because,
                                                     string fix,
                                                     string callerFilePath,
                                                     string callerMemberName,
                                                     int callerLineNumber,
                                                     Assembly callingAssembly)
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Detect if we're comparing collections (but not strings)
            var isCollectionComparison = expectedValue is IEnumerable && actualValue is IEnumerable &&
                                         expectedValue is not string && actualValue is not string;

            // Header
            var title = isCollectionComparison
                            ? (expectEqual
                                   ? "COLLECTION EQUALITY FAILED - ORDER MATTERS"
                                   : "COLLECTION EQUALITY FAILED - VALUES ARE EQUAL")
                            : (expectEqual
                                   ? "EQUALITY FAILED - VALUES NOT EQUAL"
                                   : "EQUALITY FAILED - VALUES ARE EQUAL");

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = isCollectionComparison
                              ? (expectEqual
                                     ? "Expected collections to be equal (same elements in the same order) but they differ."
                                     : "Expected collections to be different but they are equal.")
                              : (expectEqual
                                     ? "Expected values to be equal but they differ."
                                     : "Expected values to be different but they are equal.");

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);

            if (isCollectionComparison && expectEqual)
            {
                // Collection-specific details
                var expList = ((IEnumerable)expectedValue!).Cast<object?>().ToList();
                var actList = ((IEnumerable)actualValue!).Cast<object?>().ToList();

                sb.AppendLine($"{"Expected",-15} : {expectedName}");
                sb.AppendLine($"{"Actual",-15} : {actualName}");
                sb.AppendLine($"{"Expected Count",-15} : {expList.Count}");
                sb.AppendLine($"{"Actual Count",-15} : {actList.Count}");
                sb.AppendLine();

                // Show element comparison
                var maxDisplay = Math.Min(10, Math.Max(expList.Count, actList.Count));

                if (maxDisplay > 0)
                {
                    sb.AppendLine("Element Comparison:");
                    sb.AppendLine($"{"Index",-8} {"Expected",-30} {"Actual",-30} {"Match",-10}");
                    sb.AppendLine(new string('-', 78));

                    for (var i = 0; i < maxDisplay; i++)
                    {
                        var expectedElem = i < expList.Count ? expList[i]?.ToString() ?? "null" : "<missing>";
                        var actualElem = i < actList.Count ? actList[i]?.ToString() ?? "null" : "<missing>";

                        var match = i < expList.Count && i < actList.Count &&
                                    Equals(expList[i], actList[i]);

                        // Truncate long values
                        if (expectedElem.Length > 25)
                        {
                            expectedElem = expectedElem[..25] + "...";
                        }

                        if (actualElem.Length > 25)
                        {
                            actualElem = actualElem[..25] + "...";
                        }

                        var matchSymbol = HttpClientAssertExtensions.GetService<ITextDecorator>(callingAssembly).Symbol(match ? OutputSymbol.Match : OutputSymbol.Mismatch);
                        sb.AppendLine($"{i,-8} {expectedElem,-30} {actualElem,-30} {matchSymbol,-10}");
                    }

                    if (Math.Max(expList.Count, actList.Count) > maxDisplay)
                    {
                        sb.AppendLine($"... ({Math.Max(expList.Count, actList.Count) - maxDisplay} more elements)");
                    }
                }

                sb.AppendLine();
            }
            else
            {
                // Standard value details
                sb.AppendLine($"{"Expected",-10} : {expectedName}");
                sb.AppendLine($"{"Actual",-10} : {actualName}");
                sb.AppendLine($"{"Type",-10} : {typeof(T).Name}");
                sb.AppendLine();
                sb.AppendLine($"{"Expected Value",-15} : {FormatValue(expectedValue)}");
                sb.AppendLine($"{"Actual Value",-15} : {FormatValue(actualValue)}");
                sb.AppendLine($"{"Are Equal",-15} : {Equals(expectedValue, actualValue)}");
                sb.AppendLine();
            }

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = isCollectionComparison
                                        ? (expectEqual
                                               ? new[]
                                                 {
                                                     $"Verify that '{actualName}' is populated with the correct elements in the correct order", $"Check if the ordering logic for '{actualName}' matches the expected sequence", "Consider using AreEquivalent() if order doesn't matter",
                                                     "Review the data source or transformation that produces the actual collection"
                                                 }
                                               : new[] { $"Ensure '{actualName}' generates unique values for this scenario", $"Check if '{expectedName}' and '{actualName}' should use different sources", "Verify the logic that differentiates these values" })
                                        : (expectEqual
                                               ? new[]
                                                 {
                                                     $"Verify that '{actualName}' is calculated correctly", $"Check the source of '{actualName}' for incorrect values", $"Ensure '{expectedName}' matches the actual business requirements",
                                                     "Consider if custom equality comparison is needed"
                                                 }
                                               : new[] { $"Ensure '{actualName}' generates unique values for this scenario", $"Check if '{expectedName}' and '{actualName}' should use different sources", "Verify the logic that differentiates these values" });

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Helper to format values for display
        internal static string FormatValue<T>(T? value)
        {
            if (value is null)
            {
                return "null";
            }

            if (value is string str)
            {
                return $"\"{str}\"";
            }

            return value.ToString() ?? "(no ToString)";
        }
    }
}
