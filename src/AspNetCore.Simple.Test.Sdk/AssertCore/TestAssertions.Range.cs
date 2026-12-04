using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsInRange</c>.</summary>
        internal void IsInRange<T>(T value,
                                   T min,
                                   T max,
                                   string because,
                                   string fix,
                                   string valueName,
                                   string callerFilePath,
                                   string callerMemberName,
                                   int callerLineNumber,
                                   Assembly callingAssembly) where T : IComparable<T>
        {
            if (value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0)
            {
                return;
            }

            var output = BuildNumericRangeOutput(expectInRange: true,
                                                   valueName: valueName,
                                                   actualValue: value,
                                                   minValue: min,
                                                   maxValue: max,
                                                   valueType: typeof(T),
                                                   because: because,
                                                   fix: fix,
                                                   callerFilePath: callerFilePath,
                                                   callerMemberName: callerMemberName,
                                                   callerLineNumber: callerLineNumber,
                                                   callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsOutOfRange</c>.</summary>
        internal void IsOutOfRange<T>(T value,
                                      T min,
                                      T max,
                                      string because,
                                      string fix,
                                      string valueName,
                                      string callerFilePath,
                                      string callerMemberName,
                                      int callerLineNumber,
                                      Assembly callingAssembly) where T : IComparable<T>
        {
            if (value.CompareTo(min) < 0 || value.CompareTo(max) > 0)
            {
                return;
            }

            var output = BuildNumericRangeOutput(expectInRange: false,
                                                   valueName: valueName,
                                                   actualValue: value,
                                                   minValue: min,
                                                   maxValue: max,
                                                   valueType: typeof(T),
                                                   because: because,
                                                   fix: fix,
                                                   callerFilePath: callerFilePath,
                                                   callerMemberName: callerMemberName,
                                                   callerLineNumber: callerLineNumber,
                                                   callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building range assertion output
        private static string BuildNumericRangeOutput<T>(bool expectInRange,
                                                           string valueName,
                                                           T actualValue,
                                                           T minValue,
                                                           T maxValue,
                                                           Type valueType,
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
            var title = expectInRange
                            ? "RANGE CHECK - VALUE OUT OF RANGE"
                            : "RANGE CHECK - VALUE IN RANGE";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = expectInRange
                              ? $"Expected value to be within range [{minValue}, {maxValue}] but it was outside."
                              : $"Expected value to be outside range [{minValue}, {maxValue}] but it was inside.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {valueName}");
            sb.AppendLine($"{"Type",-10} : {valueType.Name}");
            sb.AppendLine($"{"Value",-10} : {actualValue}");
            sb.AppendLine($"{"Min",-10} : {minValue}");
            sb.AppendLine($"{"Max",-10} : {maxValue}");
            sb.AppendLine($"{"Expected",-10} : {(expectInRange ? "In Range" : "Out of Range")}");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = expectInRange
                                        ? new[]
                                          {
                                              $"Verify that '{valueName}' is calculated correctly to fall within [{minValue}, {maxValue}]", $"Check boundary conditions that might push '{valueName}' outside the valid range", $"Consider adjusting the range limits if [{minValue}, {maxValue}] is too restrictive",
                                              $"Review input validation or data transformation logic for '{valueName}'"
                                          }
                                        : new[]
                                          {
                                              $"Ensure '{valueName}' is set to a value outside [{minValue}, {maxValue}]", $"Review the logic that generates '{valueName}' to avoid the excluded range", $"Check if the range boundaries [{minValue}, {maxValue}] are correctly defined",
                                              $"Verify that edge cases don't accidentally fall within the restricted range"
                                          };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
