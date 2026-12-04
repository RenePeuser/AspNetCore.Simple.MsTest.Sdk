using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsAfter</c>.</summary>
        internal void IsAfter(DateTimeOffset actual,
                              DateTimeOffset expected,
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

            var output = BuildDateTimeOffsetComparisonOutput(comparisonType: "AFTER",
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
        internal void IsBefore(DateTimeOffset actual,
                               DateTimeOffset expected,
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

            var output = BuildDateTimeOffsetComparisonOutput(comparisonType: "BEFORE",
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
        internal void IsInRange(DateTimeOffset actual,
                                DateTimeOffset start,
                                DateTimeOffset end,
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

            var output = BuildDateTimeOffsetRangeOutput(actual: actual,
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
        internal void IsCloseTo(DateTimeOffset actual,
                                DateTimeOffset expected,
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

            var output = BuildDateTimeOffsetToleranceOutput(actual: actual,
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

        /// <summary>Neutral logic of <c>HasOffset</c>.</summary>
        internal void HasOffset(DateTimeOffset actual,
                                TimeSpan expectedOffset,
                                string because,
                                string fix,
                                string actualName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly)
        {
            if (actual.Offset == expectedOffset)
            {
                return;
            }

            var output = BuildDateTimeOffsetOffsetOutput(actual: actual,
                                                         expectedOffset: expectedOffset,
                                                         actualName: actualName,
                                                         because: because,
                                                         fix: fix,
                                                         callerFilePath: callerFilePath,
                                                         callerMemberName: callerMemberName,
                                                         callerLineNumber: callerLineNumber,
                                                         callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsUtc</c>.</summary>
        internal void IsUtc(DateTimeOffset actual,
                            string because,
                            string fix,
                            string actualName,
                            string callerFilePath,
                            string callerMemberName,
                            int callerLineNumber,
                            Assembly callingAssembly)
        {
            if (actual.Offset == TimeSpan.Zero)
            {
                return;
            }

            var output = BuildDateTimeOffsetOffsetOutput(actual: actual,
                                                         expectedOffset: TimeSpan.Zero,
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
        internal void IsLocal(DateTimeOffset actual,
                              string because,
                              string fix,
                              string actualName,
                              string callerFilePath,
                              string callerMemberName,
                              int callerLineNumber,
                              Assembly callingAssembly)
        {
            var localOffset = TimeZoneInfo.Local.GetUtcOffset(actual.DateTime);

            if (actual.Offset == localOffset)
            {
                return;
            }

            var output = BuildDateTimeOffsetOffsetOutput(actual: actual,
                                                         expectedOffset: localOffset,
                                                         actualName: actualName,
                                                         because: because,
                                                         fix: fix,
                                                         callerFilePath: callerFilePath,
                                                         callerMemberName: callerMemberName,
                                                         callerLineNumber: callerLineNumber,
                                                         isLocalCheck: true,
                                                         callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building DateTimeOffset comparison output
        private static string BuildDateTimeOffsetComparisonOutput(string comparisonType,
                                                                  DateTimeOffset actual,
                                                                  DateTimeOffset expected,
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
            var title = $"DATETIMEOFFSET COMPARISON - EXPECTED {comparisonType}";
            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = comparisonType == "AFTER"
                              ? "Expected DateTimeOffset to be after the comparison value but it was not."
                              : "Expected DateTimeOffset to be before the comparison value but it was not.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-10} : {actualName}");
            sb.AppendLine($"{"Actual",-10} : {actual:O}");
            sb.AppendLine($"{"Expected",-10} : {comparisonType} {expected:O}");

            var difference = actual > expected ? actual - expected : expected - actual;
            var direction = actual > expected ? "ahead" : "behind";
            sb.AppendLine($"{"Difference",-10} : {difference.TotalSeconds:F3} seconds ({direction})");

            sb.AppendLine($"{"Actual TZ",-10} : UTC{(actual.Offset >= TimeSpan.Zero ? "+" : "")}{actual.Offset:hh\\:mm}");
            sb.AppendLine($"{"Expected TZ",-10} : UTC{(expected.Offset >= TimeSpan.Zero ? "+" : "")}{expected.Offset:hh\\:mm}");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = comparisonType == "AFTER"
                                        ? new[]
                                          {
                                              $"Verify that '{actualName}' is set to a time later than the comparison value", "Check if the DateTimeOffset values are using compatible timezones", $"Review the logic that sets '{actualName}' to ensure it occurs chronologically after the expected time",
                                              "DateTimeOffset comparisons are timezone-aware and compare absolute points in time"
                                          }
                                        : new[]
                                          {
                                              $"Verify that '{actualName}' is set to a time earlier than the comparison value", "Check if the DateTimeOffset values are using compatible timezones", $"Review the logic that sets '{actualName}' to ensure it occurs chronologically before the expected time",
                                              "DateTimeOffset comparisons are timezone-aware and compare absolute points in time"
                                          };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Private helper for building DateTimeOffset range output
        private static string BuildDateTimeOffsetRangeOutput(DateTimeOffset actual,
                                                             DateTimeOffset start,
                                                             DateTimeOffset end,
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
            assertOutputHelper.BuildHeader(sb, "DATETIMEOFFSET RANGE - VALUE OUT OF RANGE");

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = "Expected DateTimeOffset to be within the specified range but it was outside the bounds.";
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
                                        $"Verify that '{actualName}' falls between {start:O} and {end:O}", "DateTimeOffset range comparisons are timezone-aware and compare absolute points in time", $"Review the logic that sets '{actualName}' to ensure it produces values within the expected range",
                                        "Consider widening the acceptable range if edge cases are valid", "Verify that the range boundaries (start/end) are correctly defined"
                                    };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Private helper for building DateTimeOffset tolerance output
        private static string BuildDateTimeOffsetToleranceOutput(DateTimeOffset actual,
                                                                 DateTimeOffset expected,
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
            assertOutputHelper.BuildHeader(sb, "DATETIMEOFFSET TOLERANCE - EXCEEDED THRESHOLD");

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = "Expected DateTimeOffset to be close to the target value within tolerance but the difference exceeded the threshold.";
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
                                        "DateTimeOffset comparisons are timezone-aware and compare absolute points in time", $"Review the logic that sets '{actualName}' to reduce the time difference"
                                    };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Private helper for building DateTimeOffset offset output
        private static string BuildDateTimeOffsetOffsetOutput(DateTimeOffset actual,
                                                              TimeSpan expectedOffset,
                                                              string actualName,
                                                              string because,
                                                              string fix,
                                                              string callerFilePath,
                                                              string callerMemberName,
                                                              int callerLineNumber,
                                                              Assembly callingAssembly,
                                                              bool isLocalCheck = false)
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Header
            var title = isLocalCheck ? "DATETIMEOFFSET OFFSET - EXPECTED LOCAL TIMEZONE" : "DATETIMEOFFSET OFFSET - UNEXPECTED OFFSET";
            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = isLocalCheck
                              ? $"Expected DateTimeOffset to have local timezone offset but it did not."
                              : $"Expected DateTimeOffset to have offset UTC{(expectedOffset >= TimeSpan.Zero ? "+" : "")}{expectedOffset:hh\\:mm} but it had a different offset.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-15} : {actualName}");
            sb.AppendLine($"{"Value",-15} : {actual:O}");
            sb.AppendLine($"{"Expected Offset",-15} : UTC{(expectedOffset >= TimeSpan.Zero ? "+" : "")}{expectedOffset:hh\\:mm}");
            sb.AppendLine($"{"Actual Offset",-15} : UTC{(actual.Offset >= TimeSpan.Zero ? "+" : "")}{actual.Offset:hh\\:mm}");

            if (isLocalCheck)
            {
                sb.AppendLine($"{"Local TZ",-15} : {TimeZoneInfo.Local.DisplayName}");
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = expectedOffset == TimeSpan.Zero
                                        ? new[]
                                          {
                                              $"Use DateTimeOffset.UtcNow instead of DateTimeOffset.Now when creating '{actualName}'", $"Convert '{actualName}' to UTC using .ToUniversalTime()", "Ensure API responses or database values return UTC timestamps",
                                              "Use .ToOffset(TimeSpan.Zero) to convert to UTC offset"
                                          }
                                        : isLocalCheck
                                            ? new[]
                                              {
                                                  $"Use DateTimeOffset.Now to get current time with local offset", $"Convert '{actualName}' to local offset using .ToLocalTime()", $"Use .ToOffset(TimeZoneInfo.Local.GetUtcOffset(dateTime)) to convert to local offset",
                                                  "Be aware that local timezone depends on the system timezone settings"
                                              }
                                            : new[]
                                              {
                                                  $"Use .ToOffset(expectedOffset) to convert '{actualName}' to the correct offset", "Verify the source of the DateTimeOffset and its timezone configuration", $"Ensure '{actualName}' is created with the correct timezone offset",
                                                  "Check if timezone conversion is happening unexpectedly"
                                              };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
