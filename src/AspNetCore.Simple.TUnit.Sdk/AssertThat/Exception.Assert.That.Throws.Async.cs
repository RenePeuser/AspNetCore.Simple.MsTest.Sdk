using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TUnit.Assertions.Exceptions;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// EXCEPTION assertions - Throws (Asynchronous)
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Asserts that the async action throws an exception of the specified type.
        /// </summary>
        /// <typeparam name="TException">The expected exception type</typeparam>
        /// <param name="action">The async action to execute</param>
        /// <param name="because">Why this exception should be thrown (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actionName">Auto-captured action expression</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when action does not throw expected exception</exception>
        /// <returns>The caught exception of type TException for further processing</returns>
        public Task<TException> ThrowsAsync<TException>(Func<Task> action,
                                                               string because,
                                                               string fix,
                                                               [CallerArgumentExpression(nameof(action))]
                                                               string actionName = "",
                                                               [CallerFilePath] string callerFilePath = "",
                                                               [CallerMemberName] string callerMemberName = "",
                                                               [CallerLineNumber] int callerLineNumber = 0) where TException : Exception
        {
            return TestAssertions.Instance.ThrowsAsync<TException>(action, because, fix, actionName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the async action throws an exception of the specified type with a specific message.
        /// </summary>
        /// <typeparam name="TException">The expected exception type</typeparam>
        /// <param name="action">The async action to execute</param>
        /// <param name="expectedMessage">The expected exception message</param>
        /// <param name="because">Why this exception should be thrown (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actionName">Auto-captured action expression</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when action does not throw expected exception or message does not match</exception>
        /// <returns>The caught exception of type TException for further processing</returns>
        public Task<TException> ThrowsWithMessageAsync<TException>(Func<Task> action,
                                                                          string expectedMessage,
                                                                          string because,
                                                                          string fix,
                                                                          [CallerArgumentExpression(nameof(action))]
                                                                          string actionName = "",
                                                                          [CallerFilePath] string callerFilePath = "",
                                                                          [CallerMemberName] string callerMemberName = "",
                                                                          [CallerLineNumber] int callerLineNumber = 0) where TException : Exception
        {
            return TestAssertions.Instance.ThrowsWithMessageAsync<TException>(action, expectedMessage, because, fix, actionName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }
    }
}