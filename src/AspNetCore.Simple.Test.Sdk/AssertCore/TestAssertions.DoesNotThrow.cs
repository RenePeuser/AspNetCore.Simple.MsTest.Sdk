using System;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>DoesNotThrow</c>.</summary>
        internal void DoesNotThrow(Action action,
                                   string because,
                                   string fix,
                                   string actionName,
                                   string callerFilePath,
                                   string callerMemberName,
                                   int callerLineNumber,
                                   Assembly callingAssembly)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "Action cannot be null");
            }

            try
            {
                action();

                return; // Success - no exception thrown
            }
            catch (Exception ex)
            {
                var output = BuildDoesNotThrowOutput(actionName: actionName,
                                                     thrownException: ex,
                                                     because: because,
                                                     fix: fix,
                                                     callerFilePath: callerFilePath,
                                                     callerMemberName: callerMemberName,
                                                     callerLineNumber: callerLineNumber,
                                                     callingAssembly: callingAssembly);

                throw Failure.Create(output);
            }
        }

        /// <summary>Neutral logic of <c>DoesNotThrowAsync</c>.</summary>
        internal async Task DoesNotThrowAsync(Func<Task> action,
                                              string because,
                                              string fix,
                                              string actionName,
                                              string callerFilePath,
                                              string callerMemberName,
                                              int callerLineNumber,
                                              Assembly callingAssembly)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "Action cannot be null");
            }

            try
            {
                await action().ConfigureAwait(false);

                return; // Success - no exception thrown
            }
            catch (Exception ex)
            {
                var output = BuildDoesNotThrowOutput(actionName: actionName,
                                                     thrownException: ex,
                                                     because: because,
                                                     fix: fix,
                                                     callerFilePath: callerFilePath,
                                                     callerMemberName: callerMemberName,
                                                     callerLineNumber: callerLineNumber,
                                                     callingAssembly: callingAssembly);

                throw Failure.Create(output);
            }
        }

        // Private helper for building DoesNotThrow assertion output
        internal static string BuildDoesNotThrowOutput(string actionName,
                                                       Exception thrownException,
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
            assertOutputHelper.BuildHeader(sb, "EXCEPTION THROWN - EXPECTED NO EXCEPTION");

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            assertOutputHelper.BuildProblemSection(sb,
                                                   "Expected action to execute without throwing an exception, but an exception was thrown.");

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Action",-15} : {actionName}");
            sb.AppendLine($"{"Exception Type",-15} : {thrownException.GetType().Name}");
            sb.AppendLine($"{"Message",-15} : {thrownException.Message}");

            if (thrownException.InnerException != null)
            {
                sb.AppendLine($"{"Inner Exception",-15} : {thrownException.InnerException.GetType().Name}");
                sb.AppendLine($"{"Inner Message",-15} : {thrownException.InnerException.Message}");
            }

            if (!string.IsNullOrEmpty(thrownException.StackTrace))
            {
                sb.AppendLine();
                sb.AppendLine("Stack Trace:");

                // Limit stack trace to first 5 lines for readability
#pragma warning disable CA1861 // Prefer static readonly fields
                var stackLines = thrownException.StackTrace.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
#pragma warning restore CA1861
                var lineCount = Math.Min(stackLines.Length, 5);

                for (var i = 0; i < lineCount; i++)
                {
                    sb.AppendLine($"  {stackLines[i].Trim()}");
                }

                if (stackLines.Length > 5)
                {
                    sb.AppendLine($"  ... ({stackLines.Length - 5} more lines)");
                }
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = new[]
                                    {
                                        $"Investigate the root cause of '{thrownException.GetType().Name}' in the action", $"Add proper error handling or validation before executing '{actionName}'", "Review the stack trace above to identify the failing code path",
                                        "Consider if this exception indicates a bug in the code under test", thrownException.InnerException != null
                                                                                                                 ? $"Check the inner exception: {thrownException.InnerException.GetType().Name}"
                                                                                                                 : "Add defensive checks to prevent this exception condition"
                                    };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
