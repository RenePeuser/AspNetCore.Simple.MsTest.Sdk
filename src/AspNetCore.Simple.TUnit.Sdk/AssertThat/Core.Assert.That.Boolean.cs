using System.Runtime.CompilerServices;
using TUnit.Assertions.Exceptions;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// BOOLEAN assertions
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Asserts that the condition is true.
        /// </summary>
        /// <param name="condition">The condition to check</param>
        /// <param name="because">Why this condition should be true (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="conditionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when condition is false</exception>
        public void IsTrue(bool condition,
                                  string because,
                                  string fix,
                                  [CallerArgumentExpression(nameof(condition))]
                                  string conditionName = "",
                                  [CallerFilePath] string callerFilePath = "",
                                  [CallerMemberName] string callerMemberName = "",
                                  [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsTrue(condition, because, fix, conditionName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the condition is false.
        /// </summary>
        /// <param name="condition">The condition to check</param>
        /// <param name="because">Why this condition should be false (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="conditionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when condition is true</exception>
        public void IsFalse(bool condition,
                                   string because,
                                   string fix,
                                   [CallerArgumentExpression(nameof(condition))]
                                   string conditionName = "",
                                   [CallerFilePath] string callerFilePath = "",
                                   [CallerMemberName] string callerMemberName = "",
                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsFalse(condition, because, fix, conditionName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

    }
}