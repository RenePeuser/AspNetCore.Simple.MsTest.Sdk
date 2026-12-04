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
        /// <summary>Neutral logic of <c>All</c>.</summary>
        internal void CollectionAll<T>(IEnumerable<T> collection,
                                       Func<T, bool> predicate,
                                       string predicateDescription,
                                       string because,
                                       string fix,
                                       string collectionName,
                                       string callerFilePath,
                                       string callerMemberName,
                                       int callerLineNumber,
                                       Assembly callingAssembly)
        {
            if (collection is null)
            {
                throw new ArgumentNullException(nameof(collection), "Collection cannot be null");
            }

            if (predicate is null)
            {
                throw new ArgumentNullException(nameof(predicate), "Predicate cannot be null");
            }

            var items = collection.ToList();
            var failingItems = items.Where(item => !predicate(item)).ToList();

            if (failingItems.Count == 0)
            {
                return;
            }

            var output = BuildCollectionPredicateOutput(predicateType: "All",
                                                        collectionName: collectionName,
                                                        predicateDescription: predicateDescription,
                                                        totalCount: items.Count,
                                                        matchingCount: items.Count - failingItems.Count,
                                                        failingItems: failingItems,
                                                        because: because,
                                                        fix: fix,
                                                        callerFilePath: callerFilePath,
                                                        callerMemberName: callerMemberName,
                                                        callerLineNumber: callerLineNumber,
                                                        callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>Any</c>.</summary>
        internal void CollectionAny<T>(IEnumerable<T> collection,
                                       Func<T, bool> predicate,
                                       string predicateDescription,
                                       string because,
                                       string fix,
                                       string collectionName,
                                       string callerFilePath,
                                       string callerMemberName,
                                       int callerLineNumber,
                                       Assembly callingAssembly)
        {
            if (collection is null)
            {
                throw new ArgumentNullException(nameof(collection), "Collection cannot be null");
            }

            if (predicate is null)
            {
                throw new ArgumentNullException(nameof(predicate), "Predicate cannot be null");
            }

            var items = collection.ToList();
            var hasMatch = items.Any(predicate);

            if (hasMatch)
            {
                return;
            }

            var output = BuildCollectionPredicateOutput(predicateType: "Any",
                                                        collectionName: collectionName,
                                                        predicateDescription: predicateDescription,
                                                        totalCount: items.Count,
                                                        matchingCount: 0,
                                                        failingItems: items,
                                                        because: because,
                                                        fix: fix,
                                                        callerFilePath: callerFilePath,
                                                        callerMemberName: callerMemberName,
                                                        callerLineNumber: callerLineNumber,
                                                        callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>None</c>.</summary>
        internal void CollectionNone<T>(IEnumerable<T> collection,
                                        Func<T, bool> predicate,
                                        string predicateDescription,
                                        string because,
                                        string fix,
                                        string collectionName,
                                        string callerFilePath,
                                        string callerMemberName,
                                        int callerLineNumber,
                                        Assembly callingAssembly)
        {
            if (collection is null)
            {
                throw new ArgumentNullException(nameof(collection), "Collection cannot be null");
            }

            if (predicate is null)
            {
                throw new ArgumentNullException(nameof(predicate), "Predicate cannot be null");
            }

            var items = collection.ToList();
            var matchingItems = items.Where(predicate).ToList();

            if (matchingItems.Count == 0)
            {
                return;
            }

            var output = BuildCollectionPredicateOutput(predicateType: "None",
                                                        collectionName: collectionName,
                                                        predicateDescription: predicateDescription,
                                                        totalCount: items.Count,
                                                        matchingCount: matchingItems.Count,
                                                        failingItems: matchingItems,
                                                        because: because,
                                                        fix: fix,
                                                        callerFilePath: callerFilePath,
                                                        callerMemberName: callerMemberName,
                                                        callerLineNumber: callerLineNumber,
                                                        callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>Single</c>.</summary>
        internal void CollectionSingle<T>(IEnumerable<T> collection,
                                          Func<T, bool> predicate,
                                          string predicateDescription,
                                          string because,
                                          string fix,
                                          string collectionName,
                                          string callerFilePath,
                                          string callerMemberName,
                                          int callerLineNumber,
                                          Assembly callingAssembly)
        {
            if (collection is null)
            {
                throw new ArgumentNullException(nameof(collection), "Collection cannot be null");
            }

            if (predicate is null)
            {
                throw new ArgumentNullException(nameof(predicate), "Predicate cannot be null");
            }

            var items = collection.ToList();
            var matchingItems = items.Where(predicate).ToList();

            if (matchingItems.Count == 1)
            {
                return;
            }

            var output = BuildCollectionPredicateOutput(predicateType: "Single",
                                                        collectionName: collectionName,
                                                        predicateDescription: predicateDescription,
                                                        totalCount: items.Count,
                                                        matchingCount: matchingItems.Count,
                                                        failingItems: matchingItems,
                                                        because: because,
                                                        fix: fix,
                                                        callerFilePath: callerFilePath,
                                                        callerMemberName: callerMemberName,
                                                        callerLineNumber: callerLineNumber,
                                                        callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building collection predicate assertion output
        private static string BuildCollectionPredicateOutput<T>(string predicateType,
                                                                string collectionName,
                                                                string predicateDescription,
                                                                int totalCount,
                                                                int matchingCount,
                                                                List<T> failingItems,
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
            var title = predicateType switch
            {
                "All" => "COLLECTION PREDICATE FAILED - NOT ALL ITEMS MATCH",
                "Any" => "COLLECTION PREDICATE FAILED - NO ITEMS MATCH",
                "None" => "COLLECTION PREDICATE FAILED - SOME ITEMS MATCH",
                "Single" => "COLLECTION PREDICATE FAILED - EXPECTED EXACTLY ONE MATCH",
                _ => "COLLECTION PREDICATE FAILED"
            };

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = predicateType switch
            {
                "All" => $"Expected all items to satisfy the predicate, but {failingItems.Count} item(s) did not.",
                "Any" => "Expected at least one item to satisfy the predicate, but no items matched.",
                "None" => $"Expected no items to satisfy the predicate, but {matchingCount} item(s) did.",
                "Single" => matchingCount == 0
                                ? "Expected exactly one item to satisfy the predicate, but no items matched."
                                : $"Expected exactly one item to satisfy the predicate, but {matchingCount} items matched.",
                _ => "Collection predicate assertion failed."
            };

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Collection",-15} : {collectionName}");
            sb.AppendLine($"{"Predicate",-15} : {predicateDescription}");
            sb.AppendLine($"{"Total Items",-15} : {totalCount}");
            sb.AppendLine($"{"Matching Items",-15} : {matchingCount}");
            sb.AppendLine($"{"Expected",-15} : {CollectionGetExpectedDescription(predicateType)}");
            sb.AppendLine();

            // Show sample items (limit to first 5)
            if (failingItems.Count > 0)
            {
                var itemLabel = predicateType switch
                {
                    "All" => "Items that failed predicate",
                    "None" => "Items that unexpectedly matched",
                    _ => "Items found"
                };

                sb.AppendLine($"{itemLabel}:");
                var itemsToShow = failingItems.Take(5).ToList();

                for (var i = 0; i < itemsToShow.Count; i++)
                {
                    sb.AppendLine($"  [{i}] {itemsToShow[i]?.ToString() ?? "(null)"}");
                }

                if (failingItems.Count > 5)
                {
                    sb.AppendLine($"  ... and {failingItems.Count - 5} more item(s)");
                }

                sb.AppendLine();
            }

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = predicateType switch
            {
                "All" => new[] { $"Review the items in '{collectionName}' that failed the predicate", $"Verify that the data source for '{collectionName}' produces items matching '{predicateDescription}'", "Check if the predicate logic is correct and matches your requirements" },
                "Any" => new[] { $"Ensure '{collectionName}' is populated with items matching '{predicateDescription}'", $"Verify the data source for '{collectionName}' is correct", "Check if the collection is empty or if the predicate logic needs adjustment" },
                "None" => new[] { $"Review the items in '{collectionName}' that unexpectedly match '{predicateDescription}'", $"Verify that '{collectionName}' is filtered correctly before this assertion", "Check if the predicate logic correctly identifies items to exclude" },
                "Single" => matchingCount == 0
                                ? new[] { $"Ensure '{collectionName}' contains at least one item matching '{predicateDescription}'", $"Verify the data source for '{collectionName}' includes the expected item", "Check if the predicate is too restrictive" }
                                : new[] { $"Ensure '{collectionName}' contains exactly one item matching '{predicateDescription}'", $"Remove duplicate items from '{collectionName}' or refine the predicate", "Check if the predicate is too broad and matches multiple items" },
                _ => new[] { $"Review the items in '{collectionName}'", "Verify the predicate logic is correct" }
            };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        private static string CollectionGetExpectedDescription(string predicateType)
        {
            return predicateType switch
            {
                "All" => "All items match",
                "Any" => "At least one item matches",
                "None" => "No items match",
                "Single" => "Exactly one item matches",
                _ => "Unknown"
            };
        }
    }
}
