using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsCloseTo</c>.</summary>
        internal void IsCloseTo(double actual,
                                double expected,
                                double tolerance,
                                string because,
                                string fix,
                                string actualName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly)
        {
            if (tolerance < 0)
            {
                throw new ArgumentException("Tolerance must be non-negative", nameof(tolerance));
            }

            var difference = Math.Abs(actual - expected);

            if (difference <= tolerance)
            {
                return;
            }

            var output = BuildNumericToleranceOutput(actual: actual,
                                              expected: expected,
                                              tolerance: tolerance,
                                              difference: difference,
                                              typeName: "double",
                                              valueName: actualName,
                                              because: because,
                                              fix: fix,
                                              callerFilePath: callerFilePath,
                                              callerMemberName: callerMemberName,
                                              callerLineNumber: callerLineNumber,
                                              callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsCloseTo</c>.</summary>
        internal void IsCloseTo(decimal actual,
                                decimal expected,
                                decimal tolerance,
                                string because,
                                string fix,
                                string actualName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly)
        {
            if (tolerance < 0)
            {
                throw new ArgumentException("Tolerance must be non-negative", nameof(tolerance));
            }

            var difference = Math.Abs(actual - expected);

            if (difference <= tolerance)
            {
                return;
            }

            var output = BuildNumericToleranceOutput(actual: (double)actual,
                                              expected: (double)expected,
                                              tolerance: (double)tolerance,
                                              difference: (double)difference,
                                              typeName: "decimal",
                                              valueName: actualName,
                                              because: because,
                                              fix: fix,
                                              callerFilePath: callerFilePath,
                                              callerMemberName: callerMemberName,
                                              callerLineNumber: callerLineNumber,
                                              callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsCloseTo</c>.</summary>
        internal void IsCloseTo(float actual,
                                float expected,
                                float tolerance,
                                string because,
                                string fix,
                                string actualName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly)
        {
            if (tolerance < 0)
            {
                throw new ArgumentException("Tolerance must be non-negative", nameof(tolerance));
            }

            var difference = Math.Abs(actual - expected);

            if (difference <= tolerance)
            {
                return;
            }

            var output = BuildNumericToleranceOutput(actual: actual,
                                              expected: expected,
                                              tolerance: tolerance,
                                              difference: difference,
                                              typeName: "float",
                                              valueName: actualName,
                                              because: because,
                                              fix: fix,
                                              callerFilePath: callerFilePath,
                                              callerMemberName: callerMemberName,
                                              callerLineNumber: callerLineNumber,
                                              callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building tolerance assertion output
        private static string BuildNumericToleranceOutput(double actual,
                                                   double expected,
                                                   double tolerance,
                                                   double difference,
                                                   string typeName,
                                                   string valueName,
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
            var title = "TOLERANCE CHECK FAILED - VALUE OUT OF RANGE";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = $"Expected value to be within tolerance of {expected:G} but the difference exceeded the allowed threshold.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-15} : {valueName}");
            sb.AppendLine($"{"Type",-15} : {typeName}");
            sb.AppendLine($"{"Actual",-15} : {actual:G}");
            sb.AppendLine($"{"Expected",-15} : {expected:G}");
            sb.AppendLine($"{"Tolerance",-15} : ±{tolerance:G}");
            sb.AppendLine($"{"Difference",-15} : {difference:G}");
            sb.AppendLine($"{"Valid Range",-15} : [{expected - tolerance:G} to {expected + tolerance:G}]");
            sb.AppendLine($"{"Exceeded By",-15} : {difference - tolerance:G}");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = new[]
                                    {
                                        $"Review the calculation that produces '{valueName}' to ensure it matches the expected formula", $"Check if the tolerance of ±{tolerance:G} is appropriate for this scenario", $"Verify input values used in computing '{valueName}' are correct",
                                        "Consider if rounding errors or floating-point precision issues are affecting the result"
                                    };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
