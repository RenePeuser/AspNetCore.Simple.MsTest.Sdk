using System.Diagnostics.CodeAnalysis;
using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsNull</c> for reference types.</summary>
        internal void IsNull<T>(T? value,
                                string because,
                                string fix,
                                string valueName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly) where T : class
        {
            if (value is null)
            {
                return;
            }

            var output = BuildNullAssertionOutput(expectNull: true,
                                                  valueName: valueName,
                                                  actualValue: value,
                                                  actualType: typeof(T),
                                                  because: because,
                                                  fix: fix,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber,
                                                  callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsNotNull</c> for reference types.</summary>
        internal void IsNotNull<T>([NotNull] T? value,
                                   string because,
                                   string fix,
                                   string valueName,
                                   string callerFilePath,
                                   string callerMemberName,
                                   int callerLineNumber,
                                   Assembly callingAssembly) where T : class
        {
            if (value is not null)
            {
                return;
            }

            var output = BuildNullAssertionOutput<T>(expectNull: false,
                                                     valueName: valueName,
                                                     actualValue: null,
                                                     actualType: typeof(T),
                                                     because: because,
                                                     fix: fix,
                                                     callerFilePath: callerFilePath,
                                                     callerMemberName: callerMemberName,
                                                     callerLineNumber: callerLineNumber,
                                                     callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building null assertion output
        internal static string BuildNullAssertionOutput<T>(bool expectNull,
                                                           string valueName,
                                                           T? actualValue,
                                                           Type actualType,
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
            var title = expectNull
                            ? "NULL REFERENCE - EXPECTED NULL"
                            : "NULL REFERENCE - EXPECTED NON-NULL";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = expectNull
                              ? "Expected value to be null but received a non-null object."
                              : "Expected value to be non-null but received null.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {valueName}");
            sb.AppendLine($"{"Type",-10} : {actualType.Name}");
            sb.AppendLine($"{"Value",-10} : {(actualValue is null ? "null" : actualValue.ToString() ?? "(no ToString)")}");
            sb.AppendLine($"{"Expected",-10} : {(expectNull ? "null" : "Non-null object")}");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = expectNull
                                        ? new[] { $"Ensure the code that sets '{valueName}' returns null for this scenario", $"Review the logic that creates or assigns '{valueName}'" }
                                        : new[] { $"Verify that '{valueName}' is properly initialized before this assertion", $"Check for null returns in methods that populate '{valueName}'", "Add null checks or default values in the code under test" };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
