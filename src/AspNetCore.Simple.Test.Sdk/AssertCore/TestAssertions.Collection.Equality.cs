using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>AreEqual</c>.</summary>
        internal void CollectionAreEqual<T>(IEnumerable<T> expected,
                                            IEnumerable<T> actual,
                                            string because,
                                            string fix,
                                            string expectedName,
                                            string actualName,
                                            string callerFilePath,
                                            string callerMemberName,
                                            int callerLineNumber,
                                            Assembly callingAssembly)
        {
            if (expected is null && actual is null)
            {
                return;
            }

            if (expected is null || actual is null)
            {
                var output = BuildCollectionEqualityOutput(expectedCollection: expected,
                                                           actualCollection: actual,
                                                           expectedName: expectedName,
                                                           actualName: actualName,
                                                           because: because,
                                                           fix: fix,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber,
                                                           checkOrder: true,
                                                           callingAssembly: callingAssembly);

                throw Failure.Create(output);
            }

            var expectedList = expected.ToList();
            var actualList = actual.ToList();

            if (expectedList.Count != actualList.Count || !expectedList.SequenceEqual(actualList))
            {
                var output = BuildCollectionEqualityOutput(expectedCollection: expected,
                                                           actualCollection: actual,
                                                           expectedName: expectedName,
                                                           actualName: actualName,
                                                           because: because,
                                                           fix: fix,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber,
                                                           checkOrder: true,
                                                           callingAssembly: callingAssembly);

                throw Failure.Create(output);
            }
        }

        /// <summary>Neutral logic of <c>AreEquivalent</c>.</summary>
        internal void CollectionAreEquivalent<T>(IEnumerable<T> expected,
                                                 IEnumerable<T> actual,
                                                 string because,
                                                 string fix,
                                                 string expectedName,
                                                 string actualName,
                                                 string callerFilePath,
                                                 string callerMemberName,
                                                 int callerLineNumber,
                                                 Assembly callingAssembly)
        {
            if (expected is null && actual is null)
            {
                return;
            }

            if (expected is null || actual is null)
            {
                var output = BuildCollectionEqualityOutput(expectedCollection: expected,
                                                           actualCollection: actual,
                                                           expectedName: expectedName,
                                                           actualName: actualName,
                                                           because: because,
                                                           fix: fix,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber,
                                                           checkOrder: false,
                                                           callingAssembly: callingAssembly);

                throw Failure.Create(output);
            }

            var expectedList = expected.ToList();
            var actualList = actual.ToList();

            // Check if collections have same elements regardless of order
            if (expectedList.Count != actualList.Count ||
                !expectedList.OrderBy(x => x).SequenceEqual(actualList.OrderBy(x => x)))
            {
                var output = BuildCollectionEqualityOutput(expectedCollection: expected,
                                                           actualCollection: actual,
                                                           expectedName: expectedName,
                                                           actualName: actualName,
                                                           because: because,
                                                           fix: fix,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber,
                                                           checkOrder: false,
                                                           callingAssembly: callingAssembly);

                throw Failure.Create(output);
            }
        }

        // Private helper for building collection equality output
        private static string BuildCollectionEqualityOutput<T>(IEnumerable<T>? expectedCollection,
                                                               IEnumerable<T>? actualCollection,
                                                               string expectedName,
                                                               string actualName,
                                                               string because,
                                                               string fix,
                                                               string callerFilePath,
                                                               string callerMemberName,
                                                               int callerLineNumber,
                                                               bool checkOrder,
                                                               Assembly callingAssembly)
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Header
            var title = checkOrder
                            ? "COLLECTION EQUALITY FAILED - ORDER MATTERS"
                            : "COLLECTION EQUIVALENCE FAILED - ORDER IGNORED";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = checkOrder
                              ? "Expected collections to be equal (same elements in the same order) but they differ."
                              : "Expected collections to be equivalent (same elements, order doesn't matter) but they differ.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);

            if (expectedCollection is null || actualCollection is null)
            {
                sb.AppendLine($"{"Expected",-15} : {expectedName}");
                sb.AppendLine($"{"Actual",-15} : {actualName}");
                sb.AppendLine($"{"Expected Value",-15} : {(expectedCollection is null ? "null" : "[collection]")}");
                sb.AppendLine($"{"Actual Value",-15} : {(actualCollection is null ? "null" : "[collection]")}");
            }
            else
            {
                var expectedList = expectedCollection.ToList();
                var actualList = actualCollection.ToList();

                sb.AppendLine($"{"Expected",-15} : {expectedName}");
                sb.AppendLine($"{"Actual",-15} : {actualName}");
                sb.AppendLine($"{"Expected Count",-15} : {expectedList.Count}");
                sb.AppendLine($"{"Actual Count",-15} : {actualList.Count}");
                sb.AppendLine();

                // Show elements comparison
                var maxDisplay = Math.Min(10, Math.Max(expectedList.Count, actualList.Count));

                sb.AppendLine("Element Comparison:");
                sb.AppendLine($"{"Index",-8} {"Expected",-30} {"Actual",-30} {"Match",-10}");
                sb.AppendLine(new string('-', 78));

                for (var i = 0; i < maxDisplay; i++)
                {
                    var expectedValue = i < expectedList.Count ? expectedList[i]?.ToString() ?? "null" : "<missing>";
                    var actualValue = i < actualList.Count ? actualList[i]?.ToString() ?? "null" : "<missing>";

                    var match = i < expectedList.Count && i < actualList.Count &&
                                EqualityComparer<T>.Default.Equals(expectedList[i], actualList[i]);

                    // Truncate long values
                    if (expectedValue.Length > 25)
                    {
                        expectedValue = expectedValue[..25] + "...";
                    }

                    if (actualValue.Length > 25)
                    {
                        actualValue = actualValue[..25] + "...";
                    }

                    var matchSymbol = HttpClientAssertExtensions.GetService<ITextDecorator>(callingAssembly).Symbol(match ? OutputSymbol.Match : OutputSymbol.Mismatch);
                    sb.AppendLine($"{i,-8} {expectedValue,-30} {actualValue,-30} {matchSymbol,-10}");
                }

                if (Math.Max(expectedList.Count, actualList.Count) > maxDisplay)
                {
                    sb.AppendLine($"... ({Math.Max(expectedList.Count, actualList.Count) - maxDisplay} more elements)");
                }

                sb.AppendLine();

                // Find missing/extra elements for equivalence check
                if (!checkOrder)
                {
                    var missingInActual = expectedList.Except(actualList).ToList();
                    var extraInActual = actualList.Except(expectedList).ToList();

                    if (missingInActual.Any())
                    {
                        sb.AppendLine($"Missing in Actual ({missingInActual.Count}):");

                        foreach (var item in missingInActual.Take(5))
                        {
                            sb.AppendLine($"  - {item}");
                        }

                        if (missingInActual.Count > 5)
                        {
                            sb.AppendLine($"  ... and {missingInActual.Count - 5} more");
                        }

                        sb.AppendLine();
                    }

                    if (extraInActual.Any())
                    {
                        sb.AppendLine($"Extra in Actual ({extraInActual.Count}):");

                        foreach (var item in extraInActual.Take(5))
                        {
                            sb.AppendLine($"  - {item}");
                        }

                        if (extraInActual.Count > 5)
                        {
                            sb.AppendLine($"  ... and {extraInActual.Count - 5} more");
                        }

                        sb.AppendLine();
                    }
                }
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = checkOrder
                                        ? new[]
                                          {
                                              $"Verify that '{actualName}' is populated with the correct elements in the correct order", $"Check if the ordering logic for '{actualName}' matches the expected sequence", $"Consider using AreEquivalent() if order doesn't matter",
                                              "Review the data source or transformation that produces the actual collection"
                                          }
                                        : new[]
                                          {
                                              $"Verify that '{actualName}' contains all expected elements (order is ignored)", $"Check if '{actualName}' has extra or missing elements compared to '{expectedName}'", "Review the data source or filter logic that produces the actual collection",
                                              "Ensure no duplicate handling issues affect the comparison"
                                          };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
