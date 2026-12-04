using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsAfter</c>.</summary>
        internal void IsAfter(DateTime actual,
                              DateTime expected,
                              string because,
                              string fix,
                              string actualName,
                              string callerFilePath,
                              string callerMemberName,
                              int callerLineNumber,
                              Assembly callingAssembly)
        {
            if (actual > expected)
            {
                return;
            }

            var output = BuildDateTimeComparisonOutput(comparisonType: "AFTER",
                                                       actual: actual,
                                                       expected: expected,
                                                       actualName: actualName,
                                                       because: because,
                                                       fix: fix,
                                                       callerFilePath: callerFilePath,
                                                       callerMemberName: callerMemberName,
                                                       callerLineNumber: callerLineNumber,
                                                       callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsBefore</c>.</summary>
        internal void IsBefore(DateTime actual,
                               DateTime expected,
                               string because,
                               string fix,
                               string actualName,
                               string callerFilePath,
                               string callerMemberName,
                               int callerLineNumber,
                               Assembly callingAssembly)
        {
            if (actual < expected)
            {
                return;
            }

            var output = BuildDateTimeComparisonOutput(comparisonType: "BEFORE",
                                                       actual: actual,
                                                       expected: expected,
                                                       actualName: actualName,
                                                       because: because,
                                                       fix: fix,
                                                       callerFilePath: callerFilePath,
                                                       callerMemberName: callerMemberName,
                                                       callerLineNumber: callerLineNumber,
                                                       callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsInRange</c>.</summary>
        internal void IsInRange(DateTime actual,
                                DateTime start,
                                DateTime end,
                                string because,
                                string fix,
                                string actualName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly)
        {
            if (actual >= start && actual <= end)
            {
                return;
            }

            var output = BuildDateTimeRangeOutput(actual: actual,
                                                  start: start,
                                                  end: end,
                                                  actualName: actualName,
                                                  because: because,
                                                  fix: fix,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber,
                                                  callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsCloseTo</c>.</summary>
        internal void IsCloseTo(DateTime actual,
                                DateTime expected,
                                TimeSpan tolerance,
                                string because,
                                string fix,
                                string actualName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly)
        {
            var difference = actual > expected ? actual - expected : expected - actual;

            if (difference <= tolerance)
            {
                return;
            }

            var output = BuildDateTimeToleranceOutput(actual: actual,
                                                      expected: expected,
                                                      tolerance: tolerance,
                                                      actualDifference: difference,
                                                      actualName: actualName,
                                                      because: because,
                                                      fix: fix,
                                                      callerFilePath: callerFilePath,
                                                      callerMemberName: callerMemberName,
                                                      callerLineNumber: callerLineNumber,
                                                      callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building DateTime comparison output
        private static string BuildDateTimeComparisonOutput(string comparisonType,
                                                            DateTime actual,
                                                            DateTime expected,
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

            // Header
            var title = $"DATETIME COMPARISON - EXPECTED {comparisonType}";
            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = comparisonType == "AFTER"
                              ? "Expected DateTime to be after the comparison value but it was not."
                              : "Expected DateTime to be before the comparison value but it was not.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {actualName}");
            sb.AppendLine($"{"Actual",-10} : {actual:O}");
            sb.AppendLine($"{"Expected",-10} : {comparisonType} {expected:O}");

            var difference = actual > expected ? actual - expected : expected - actual;
            var direction = actual > expected ? "ahead" : "behind";
            sb.AppendLine($"{"Difference",-10} : {difference.TotalSeconds:F3} seconds ({direction})");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = comparisonType == "AFTER"
                                        ? new[]
                                          {
                                              $"Verify that '{actualName}' is set to a time later than the comparison value", "Check if the DateTime values are using the same timezone (UTC vs Local)", $"Review the logic that sets '{actualName}' to ensure it occurs chronologically after the expected time",
                                              "Consider if you should be using UTC times for consistent comparisons"
                                          }
                                        : new[]
                                          {
                                              $"Verify that '{actualName}' is set to a time earlier than the comparison value", "Check if the DateTime values are using the same timezone (UTC vs Local)", $"Review the logic that sets '{actualName}' to ensure it occurs chronologically before the expected time",
                                              "Consider if you should be using UTC times for consistent comparisons"
                                          };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Private helper for building DateTime range output
        private static string BuildDateTimeRangeOutput(DateTime actual,
                                                       DateTime start,
                                                       DateTime end,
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

            // Header
            assertOutputHelper.BuildHeader(sb, "DATETIME RANGE - VALUE OUT OF RANGE");

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = "Expected DateTime to be within the specified range but it was outside the bounds.";
            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {actualName}");
            sb.AppendLine($"{"Actual",-10} : {actual:O}");
            sb.AppendLine($"{"Range Start",-10} : {start:O}");
            sb.AppendLine($"{"Range End",-10} : {end:O}");

            var rangeSpan = end - start;
            sb.AppendLine($"{"Range Span",-10} : {rangeSpan.TotalSeconds:F3} seconds");

            if (actual < start)
            {
                var beforeBy = start - actual;
                sb.AppendLine($"{"Status",-10} : BEFORE range by {beforeBy.TotalSeconds:F3} seconds");
            }
            else
            {
                var afterBy = actual - end;
                sb.AppendLine($"{"Status",-10} : AFTER range by {afterBy.TotalSeconds:F3} seconds");
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = new[]
                                    {
                                        $"Verify that '{actualName}' falls between {start:O} and {end:O}", "Check if the DateTime values are using the same timezone (UTC vs Local)", $"Review the logic that sets '{actualName}' to ensure it produces values within the expected range",
                                        "Consider widening the acceptable range if edge cases are valid", "Verify that the range boundaries (start/end) are correctly defined"
                                    };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Private helper for building DateTime tolerance output
        private static string BuildDateTimeToleranceOutput(DateTime actual,
                                                           DateTime expected,
                                                           TimeSpan tolerance,
                                                           TimeSpan actualDifference,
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

            // Header
            assertOutputHelper.BuildHeader(sb, "DATETIME TOLERANCE - EXCEEDED THRESHOLD");

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = "Expected DateTime to be close to the target value within tolerance but the difference exceeded the threshold.";
            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {actualName}");
            sb.AppendLine($"{"Actual",-10} : {actual:O}");
            sb.AppendLine($"{"Expected",-10} : {expected:O}");
            sb.AppendLine($"{"Tolerance",-10} : {tolerance.TotalSeconds:F3} seconds");
            sb.AppendLine($"{"Difference",-10} : {actualDifference.TotalSeconds:F3} seconds");

            var percentageOff = actualDifference.TotalSeconds / tolerance.TotalSeconds * 100;
            sb.AppendLine($"{"Exceeded By",-10} : {percentageOff:F1}% over tolerance");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = new[]
                                    {
                                        $"Verify that '{actualName}' is set close to {expected:O}", $"Consider increasing the tolerance if {tolerance.TotalSeconds:F3} seconds is too strict", "Check for timing issues or delays in the code that might cause larger differences",
                                        "Verify that both DateTime values are using the same timezone (UTC vs Local)", $"Review the logic that sets '{actualName}' to reduce the time difference", "Consider using DateTime.UtcNow instead of DateTime.Now for more predictable comparisons"
                                    };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        /// <summary>Neutral logic of <c>IsUtc</c>.</summary>
        internal void IsUtc(DateTime actual,
                            string because,
                            string fix,
                            string actualName,
                            string callerFilePath,
                            string callerMemberName,
                            int callerLineNumber,
                            Assembly callingAssembly)
        {
            if (actual.Kind == DateTimeKind.Utc)
            {
                return;
            }

            var output = BuildDateTimeKindOutput(expectedKind: DateTimeKind.Utc,
                                                 actual: actual,
                                                 actualName: actualName,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsLocal</c>.</summary>
        internal void IsLocal(DateTime actual,
                              string because,
                              string fix,
                              string actualName,
                              string callerFilePath,
                              string callerMemberName,
                              int callerLineNumber,
                              Assembly callingAssembly)
        {
            if (actual.Kind == DateTimeKind.Local)
            {
                return;
            }

            var output = BuildDateTimeKindOutput(expectedKind: DateTimeKind.Local,
                                                 actual: actual,
                                                 actualName: actualName,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsUnspecified</c>.</summary>
        internal void IsUnspecified(DateTime actual,
                                    string because,
                                    string fix,
                                    string actualName,
                                    string callerFilePath,
                                    string callerMemberName,
                                    int callerLineNumber,
                                    Assembly callingAssembly)
        {
            if (actual.Kind == DateTimeKind.Unspecified)
            {
                return;
            }

            var output = BuildDateTimeKindOutput(expectedKind: DateTimeKind.Unspecified,
                                                 actual: actual,
                                                 actualName: actualName,
                                                 because: because,
                                                 fix: fix,
                                                 callerFilePath: callerFilePath,
                                                 callerMemberName: callerMemberName,
                                                 callerLineNumber: callerLineNumber,
                                                 callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building DateTime Kind output
        private static string BuildDateTimeKindOutput(DateTimeKind expectedKind,
                                                      DateTime actual,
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

            // Header
            var title = $"DATETIME KIND - EXPECTED {expectedKind.ToString().ToUpperInvariant()}";
            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = $"Expected DateTime to have Kind = {expectedKind} but it was {actual.Kind}.";
            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {actualName}");
            sb.AppendLine($"{"Value",-10} : {actual:O}");
            sb.AppendLine($"{"Expected",-10} : DateTimeKind.{expectedKind}");
            sb.AppendLine($"{"Actual",-10} : DateTimeKind.{actual.Kind}");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = expectedKind switch
            {
                DateTimeKind.Utc => new[]
                                    {
                                        $"Use DateTime.UtcNow instead of DateTime.Now when creating '{actualName}'", $"Convert '{actualName}' to UTC using .ToUniversalTime()", $"Use DateTime.SpecifyKind({actualName}, DateTimeKind.Utc) if the value is already in UTC",
                                        "Ensure database or API responses return UTC timestamps"
                                    },
                DateTimeKind.Local => new[]
                                      {
                                          $"Use DateTime.Now instead of DateTime.UtcNow when creating '{actualName}'", $"Convert '{actualName}' to local time using .ToLocalTime()", $"Use DateTime.SpecifyKind({actualName}, DateTimeKind.Local) if the value is already in local time",
                                          "Consider if local time is appropriate or if UTC would be better for consistency"
                                      },
                DateTimeKind.Unspecified => new[]
                                            {
                                                $"Use DateTime.SpecifyKind({actualName}, DateTimeKind.Unspecified) to explicitly set the kind", $"Create '{actualName}' using the DateTime constructor without timezone information", "Review if Unspecified is appropriate or if you should use UTC or Local instead",
                                                "Be aware that Unspecified DateTimes can cause timezone-related bugs"
                                            },
                _ => Array.Empty<string>()
            };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
