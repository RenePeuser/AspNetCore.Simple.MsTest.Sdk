using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsEmpty</c>.</summary>
        internal void CollectionIsEmpty<T>(IEnumerable<T> collection,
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
                var output = BuildCollectionNullOutput(collectionName: collectionName,
                                                       because: because,
                                                       fix: fix,
                                                       callerFilePath: callerFilePath,
                                                       callerMemberName: callerMemberName,
                                                       callerLineNumber: callerLineNumber,
                                                       callingAssembly: callingAssembly);

                throw Failure.Create(output);
            }

            var materializedCollection = collection as ICollection<T> ?? collection.ToList();

            if (materializedCollection.Count == 0)
            {
                return;
            }

            var output2 = BuildCollectionEmptyOutput(expectEmpty: true,
                                                     collectionName: collectionName,
                                                     actualCount: materializedCollection.Count,
                                                     collection: materializedCollection,
                                                     because: because,
                                                     fix: fix,
                                                     callerFilePath: callerFilePath,
                                                     callerMemberName: callerMemberName,
                                                     callerLineNumber: callerLineNumber,
                                                     callingAssembly: callingAssembly);

            throw Failure.Create(output2);
        }

        /// <summary>Neutral logic of <c>IsNotEmpty</c>.</summary>
        internal void CollectionIsNotEmpty<T>(IEnumerable<T> collection,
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
                var output = BuildCollectionNullOutput(collectionName: collectionName,
                                                       because: because,
                                                       fix: fix,
                                                       callerFilePath: callerFilePath,
                                                       callerMemberName: callerMemberName,
                                                       callerLineNumber: callerLineNumber,
                                                       callingAssembly: callingAssembly);

                throw Failure.Create(output);
            }

            var materializedCollection = collection as ICollection<T> ?? collection.ToList();

            if (materializedCollection.Count > 0)
            {
                return;
            }

            var output2 = BuildCollectionEmptyOutput(expectEmpty: false,
                                                     collectionName: collectionName,
                                                     actualCount: 0,
                                                     collection: materializedCollection,
                                                     because: because,
                                                     fix: fix,
                                                     callerFilePath: callerFilePath,
                                                     callerMemberName: callerMemberName,
                                                     callerLineNumber: callerLineNumber,
                                                     callingAssembly: callingAssembly);

            throw Failure.Create(output2);
        }

        /// <summary>Neutral logic of <c>IsNullOrEmpty</c>.</summary>
        internal void CollectionIsNullOrEmpty<T>(IEnumerable<T>? collection,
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
                return;
            }

            var materializedCollection = collection as ICollection<T> ?? collection.ToList();

            if (materializedCollection.Count == 0)
            {
                return;
            }

            var output = BuildCollectionNullOrEmptyOutput(expectNullOrEmpty: true,
                                                          collectionName: collectionName,
                                                          actualCount: materializedCollection.Count,
                                                          collection: materializedCollection,
                                                          because: because,
                                                          fix: fix,
                                                          callerFilePath: callerFilePath,
                                                          callerMemberName: callerMemberName,
                                                          callerLineNumber: callerLineNumber,
                                                          callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building collection null output
        private static string BuildCollectionNullOutput(string collectionName,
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
            var title = "COLLECTION NULL - EXPECTED NON-NULL COLLECTION";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = "Expected collection to be non-null but received null.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {collectionName}");
            sb.AppendLine($"{"Value",-10} : null");
            sb.AppendLine($"{"Expected",-10} : Non-null collection");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = new[] { $"Verify that '{collectionName}' is properly initialized before this assertion", $"Check for null returns in methods that populate '{collectionName}'", "Add null checks or default empty collection in the code under test" };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Private helper for building collection empty/not empty output
        private static string BuildCollectionEmptyOutput<T>(bool expectEmpty,
                                                            string collectionName,
                                                            int actualCount,
                                                            IEnumerable<T> collection,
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
            var title = expectEmpty
                            ? "COLLECTION NOT EMPTY - EXPECTED EMPTY COLLECTION"
                            : "COLLECTION EMPTY - EXPECTED NON-EMPTY COLLECTION";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = expectEmpty
                              ? "Expected collection to be empty but it contains elements."
                              : "Expected collection to contain elements but it is empty.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {collectionName}");
            sb.AppendLine($"{"Type",-10} : {collection.GetType().Name}");
            sb.AppendLine($"{"Count",-10} : {actualCount}");
            sb.AppendLine($"{"Expected",-10} : {(expectEmpty ? "0 elements" : "At least 1 element")}");

            if (actualCount is > 0 and <= 5)
            {
                sb.AppendLine($"{"Items",-10} : [{string.Join(", ", collection.Take(5).Select(x => x?.ToString() ?? "null"))}]");
            }
            else if (actualCount > 5)
            {
                sb.AppendLine($"{"Items",-10} : [{string.Join(", ", collection.Take(5).Select(x => x?.ToString() ?? "null"))}, ...]");
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = expectEmpty
                                        ? new[] { $"Ensure the code that populates '{collectionName}' does not add elements for this scenario", $"Review the filter or query logic that produces '{collectionName}'", $"Check if elements should be removed before this assertion" }
                                        : new[] { $"Verify that the data source for '{collectionName}' contains elements", $"Check the filter or query logic that produces '{collectionName}'", $"Ensure the code that populates '{collectionName}' is executed before this assertion" };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Private helper for building collection null or empty output
        private static string BuildCollectionNullOrEmptyOutput<T>(bool expectNullOrEmpty,
                                                                  string collectionName,
                                                                  int actualCount,
                                                                  IEnumerable<T> collection,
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
            var title = "COLLECTION HAS ELEMENTS - EXPECTED NULL OR EMPTY";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = "Expected collection to be null or empty but it contains elements.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {collectionName}");
            sb.AppendLine($"{"Type",-10} : {collection.GetType().Name}");
            sb.AppendLine($"{"Count",-10} : {actualCount}");
            sb.AppendLine($"{"Expected",-10} : null or 0 elements");

            if (actualCount is > 0 and <= 5)
            {
                sb.AppendLine($"{"Items",-10} : [{string.Join(", ", collection.Take(5).Select(x => x?.ToString() ?? "null"))}]");
            }
            else if (actualCount > 5)
            {
                sb.AppendLine($"{"Items",-10} : [{string.Join(", ", collection.Take(5).Select(x => x?.ToString() ?? "null"))}, ...]");
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = new[] { $"Ensure the code that populates '{collectionName}' returns null or an empty collection for this scenario", $"Review the filter or query logic that produces '{collectionName}'", $"Check if '{collectionName}' should be cleared before this assertion" };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
