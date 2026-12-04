using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>AreNotEqual</c>.</summary>
        internal void AreNotEqual<T>(T expected,
                                     T actual,
                                     string because,
                                     string fix,
                                     string expectedName,
                                     string actualName,
                                     string callerFilePath,
                                     string callerMemberName,
                                     int callerLineNumber,
                                     Assembly callingAssembly)
        {
            if (!Equals(expected, actual))
            {
                return;
            }

            var output = BuildEqualityOutput(expectEqual: false,
                                             expectedValue: expected,
                                             actualValue: actual,
                                             expectedName: expectedName,
                                             actualName: actualName,
                                             because: because,
                                             fix: fix,
                                             callerFilePath: callerFilePath,
                                             callerMemberName: callerMemberName,
                                             callerLineNumber: callerLineNumber,
                                             callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>AreSame</c>.</summary>
        internal void AreSame<T>(T expected,
                                 T actual,
                                 string because,
                                 string fix,
                                 string expectedName,
                                 string actualName,
                                 string callerFilePath,
                                 string callerMemberName,
                                 int callerLineNumber,
                                 Assembly callingAssembly) where T : class
        {
            if (ReferenceEquals(expected, actual))
            {
                return;
            }

            var output = BuildReferenceEqualityOutput(expectSame: true,
                                                      expectedValue: expected,
                                                      actualValue: actual,
                                                      expectedName: expectedName,
                                                      actualName: actualName,
                                                      because: because,
                                                      fix: fix,
                                                      callerFilePath: callerFilePath,
                                                      callerMemberName: callerMemberName,
                                                      callerLineNumber: callerLineNumber,
                                                      callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>AreNotSame</c>.</summary>
        internal void AreNotSame<T>(T expected,
                                    T actual,
                                    string because,
                                    string fix,
                                    string expectedName,
                                    string actualName,
                                    string callerFilePath,
                                    string callerMemberName,
                                    int callerLineNumber,
                                    Assembly callingAssembly) where T : class
        {
            if (!ReferenceEquals(expected, actual))
            {
                return;
            }

            var output = BuildReferenceEqualityOutput(expectSame: false,
                                                      expectedValue: expected,
                                                      actualValue: actual,
                                                      expectedName: expectedName,
                                                      actualName: actualName,
                                                      because: because,
                                                      fix: fix,
                                                      callerFilePath: callerFilePath,
                                                      callerMemberName: callerMemberName,
                                                      callerLineNumber: callerLineNumber,
                                                      callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private helper for building reference equality assertion output
        internal static string BuildReferenceEqualityOutput<T>(bool expectSame,
                                                               T expectedValue,
                                                               T actualValue,
                                                               string expectedName,
                                                               string actualName,
                                                               string because,
                                                               string fix,
                                                               string callerFilePath,
                                                               string callerMemberName,
                                                               int callerLineNumber,
                                                               Assembly callingAssembly) where T : class
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Header
            var title = expectSame
                            ? "REFERENCE EQUALITY FAILED - DIFFERENT INSTANCES"
                            : "REFERENCE EQUALITY FAILED - SAME INSTANCE";

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = expectSame
                              ? "Expected both references to point to the same object instance, but they reference different instances."
                              : "Expected references to point to different object instances, but they reference the same instance.";

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Expected",-10} : {expectedName}");
            sb.AppendLine($"{"Actual",-10} : {actualName}");
            sb.AppendLine($"{"Type",-10} : {typeof(T).Name}");
            sb.AppendLine();
            sb.AppendLine($"{"Expected Ref",-15} : {GetReferenceEqualityInfo(expectedValue)}");
            sb.AppendLine($"{"Actual Ref",-15} : {GetReferenceEqualityInfo(actualValue)}");
            sb.AppendLine($"{"Are Same",-15} : {ReferenceEquals(expectedValue, actualValue)}");
            sb.AppendLine($"{"Are Equal",-15} : {Equals(expectedValue, actualValue)}");
            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = expectSame
                                        ? new[]
                                          {
                                              $"Ensure '{actualName}' returns the same cached/singleton instance as '{expectedName}'", $"Check if '{actualName}' is creating a new instance instead of reusing existing one", "Verify dependency injection lifetime (Singleton vs Transient vs Scoped)",
                                              "Review object creation logic to ensure proper instance sharing"
                                          }
                                        : new[]
                                          {
                                              $"Ensure '{actualName}' creates a new independent instance", $"Check if '{actualName}' is incorrectly returning a cached instance", "Verify that cloning or copying logic creates deep copies",
                                              "Review instance creation to ensure independence"
                                          };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }

        // Helper to get reference information
        private static string GetReferenceEqualityInfo<T>(T? obj) where T : class
        {
            if (obj is null)
            {
                return "null";
            }

            return $"{obj.GetType().Name}@{RuntimeHelpers.GetHashCode(obj):X8}";
        }
    }
}
