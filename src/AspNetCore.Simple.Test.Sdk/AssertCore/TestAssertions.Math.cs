using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsEven</c>.</summary>
        internal void IsEven(int value,
                             string because,
                             string fix,
                             string valueName,
                             string callerFilePath,
                             string callerMemberName,
                             int callerLineNumber,
                             Assembly callingAssembly)
        {
            if (value % 2 == 0)
            {
                return;
            }

            var output = BuildNumericMathPropertyOutput(propertyName: "Even",
                                                 propertyCheck: "divisible by 2",
                                                 valueName: valueName,
                                                 actualValue: value,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 additionalOptions: new[] { $"Ensure '{valueName}' is calculated or set to an even number", "Use modulo operation (% 2 == 0) to verify even values before this assertion", $"If '{valueName}' comes from user input, add validation or rounding logic" },
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsOdd</c>.</summary>
        internal void IsOdd(int value,
                            string because,
                            string fix,
                            string valueName,
                            string callerFilePath,
                            string callerMemberName,
                            int callerLineNumber,
                            Assembly callingAssembly)
        {
            if (value % 2 != 0)
            {
                return;
            }

            var output = BuildNumericMathPropertyOutput(propertyName: "Odd",
                                                 propertyCheck: "not divisible by 2",
                                                 valueName: valueName,
                                                 actualValue: value,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 additionalOptions: new[] { $"Ensure '{valueName}' is calculated or set to an odd number", "Use modulo operation (% 2 != 0) to verify odd values before this assertion", $"If '{valueName}' comes from user input, add validation logic" },
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsPositive</c>.</summary>
        internal void IsPositive<T>(T value,
                                    string because,
                                    string fix,
                                    string valueName,
                                    string callerFilePath,
                                    string callerMemberName,
                                    int callerLineNumber,
                                    Assembly callingAssembly) where T : IComparable<T>
        {
            dynamic zero = Convert.ChangeType(0, typeof(T));

            if (value.CompareTo(zero) > 0)
            {
                return;
            }

            var output = BuildNumericMathPropertyOutput(propertyName: "Positive",
                                                 propertyCheck: "greater than zero",
                                                 valueName: valueName,
                                                 actualValue: value,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 additionalOptions: new[]
                                                                    {
                                                                        $"Verify that '{valueName}' is set to a value greater than zero", $"Check calculations or operations that produce '{valueName}' for correctness", "Add validation to ensure positive values before this assertion",
                                                                        $"Consider using Math.Abs() if '{valueName}' should always be positive"
                                                                    },
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsNegative</c>.</summary>
        internal void IsNegative<T>(T value,
                                    string because,
                                    string fix,
                                    string valueName,
                                    string callerFilePath,
                                    string callerMemberName,
                                    int callerLineNumber,
                                    Assembly callingAssembly) where T : IComparable<T>
        {
            dynamic zero = Convert.ChangeType(0, typeof(T));

            if (value.CompareTo(zero) < 0)
            {
                return;
            }

            var output = BuildNumericMathPropertyOutput(propertyName: "Negative",
                                                 propertyCheck: "less than zero",
                                                 valueName: valueName,
                                                 actualValue: value,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 additionalOptions: new[]
                                                                    {
                                                                        $"Verify that '{valueName}' is set to a value less than zero", $"Check calculations or operations that produce '{valueName}' for correctness", "Add validation to ensure negative values before this assertion",
                                                                        "Review the business logic that should produce negative values"
                                                                    },
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsZero</c>.</summary>
        internal void IsZero<T>(T value,
                                string because,
                                string fix,
                                string valueName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly) where T : IComparable<T>
        {
            dynamic zero = Convert.ChangeType(0, typeof(T));

            if (value.CompareTo(zero) == 0)
            {
                return;
            }

            var output = BuildNumericMathPropertyOutput(propertyName: "Zero",
                                                 propertyCheck: "equal to zero",
                                                 valueName: valueName,
                                                 actualValue: value,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 additionalOptions: new[]
                                                                    {
                                                                        $"Ensure '{valueName}' is explicitly set to zero for this test scenario", $"Check that calculations involving '{valueName}' correctly result in zero", "Review the initialization or reset logic for this value",
                                                                        "Verify that default values are properly configured to zero"
                                                                    },
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building mathematical property assertion output
        private static string BuildNumericMathPropertyOutput<T>(string propertyName,
                                                         string propertyCheck,
                                                         string valueName,
                                                         T actualValue,
                                                         string because,
                                                         string fix,
                                                         string callerFilePath,
                                                         string callerMemberName,
                                                         int callerLineNumber,
                                                         string[] additionalOptions,
                                                         Assembly callingAssembly)
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Header
            var title = $"MATHEMATICAL PROPERTY FAILED - EXPECTED {propertyName.ToUpperInvariant()}";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = $"Expected value to be {propertyName.ToLowerInvariant()} ({propertyCheck}) but it was not.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {valueName}");
            sb.AppendLine($"{"Type",-10} : {typeof(T).Name}");
            sb.AppendLine($"{"Value",-10} : {actualValue}");
            sb.AppendLine($"{"Expected",-10} : {propertyName} ({propertyCheck})");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
