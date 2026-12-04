using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsTrue</c>.</summary>
        internal void IsTrue(bool condition,
                                        string because,
                                        string fix,
                                        string conditionName,
                                        string callerFilePath,
                                        string callerMemberName,
                                        int callerLineNumber,
                                        Assembly callingAssembly)
        {
            if (condition)
            {
                return;
            }

            var output = BuildBooleanOutput(expectTrue: true,
                                            conditionName: conditionName,
                                            because: because,
                                            fix: fix,
                                            callerFilePath: callerFilePath,
                                            callerMemberName: callerMemberName,
                                            callerLineNumber: callerLineNumber,
                                            callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsFalse</c>.</summary>
        internal void IsFalse(bool condition,
                                        string because,
                                        string fix,
                                        string conditionName,
                                        string callerFilePath,
                                        string callerMemberName,
                                        int callerLineNumber,
                                        Assembly callingAssembly)
        {
            if (!condition)
            {
                return;
            }

            var output = BuildBooleanOutput(expectTrue: false,
                                            conditionName: conditionName,
                                            because: because,
                                            fix: fix,
                                            callerFilePath: callerFilePath,
                                            callerMemberName: callerMemberName,
                                            callerLineNumber: callerLineNumber,
                                            callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building boolean assertion output
        internal static string BuildBooleanOutput(bool expectTrue,
                                                 string conditionName,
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
            var title = expectTrue
                            ? "CONDITION FAILED - EXPECTED TRUE"
                            : "CONDITION FAILED - EXPECTED FALSE";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = expectTrue
                              ? "Expected condition to be TRUE but it was FALSE."
                              : "Expected condition to be FALSE but it was TRUE.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Condition",-10} : {conditionName}");
            sb.AppendLine($"{"Result",-10} : {!expectTrue}");
            sb.AppendLine($"{"Expected",-10} : {expectTrue}");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = expectTrue
                                        ? new[] { $"Review the logic in '{conditionName}' to ensure it returns true", "Check the values being compared in the condition", "Verify that prerequisites for this condition are met" }
                                        : new[] { $"Review the logic in '{conditionName}' to ensure it returns false", "Check if the condition should be inverted", "Verify the expected state for this test scenario" };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
