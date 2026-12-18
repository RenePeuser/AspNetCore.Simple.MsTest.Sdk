using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TUnit.Assertions.Exceptions;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// EXCEPTION assertions - Does Not Throw (Asynchronous)
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Asserts that the async action does not throw any exception.
        /// </summary>
        /// <param name="action">The async action to execute</param>
        /// <param name="because">Why this action should not throw (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actionName">Auto-captured action expression</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when action throws an exception</exception>
        public Task DoesNotThrowAsync(Func<Task> action,
                                             string because,
                                             string fix,
                                             [CallerArgumentExpression(nameof(action))]
                                             string actionName = "",
                                             [CallerFilePath] string callerFilePath = "",
                                             [CallerMemberName] string callerMemberName = "",
                                             [CallerLineNumber] int callerLineNumber = 0)
        {
            return TestAssertions.Instance.DoesNotThrowAsync(action, because, fix, actionName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }
    }
}