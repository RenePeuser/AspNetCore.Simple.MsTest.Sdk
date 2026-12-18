using System.Runtime.CompilerServices;
using TUnit.Assertions.Exceptions;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// EQUALITY assertions
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Asserts that two values are equal using default equality comparison.
        /// </summary>
        /// <typeparam name="T">The type of the values</typeparam>
        /// <param name="expected">The expected value</param>
        /// <param name="actual">The actual value</param>
        /// <param name="because">Why these values should be equal (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="expectedName">Auto-captured variable name for expected</param>
        /// <param name="actualName">Auto-captured variable name for actual</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when values are not equal</exception>
        public void AreEqual<T>(T expected,
                                       T actual,
                                       string because,
                                       string fix,
                                       [CallerArgumentExpression(nameof(expected))]
                                       string expectedName = "",
                                       [CallerArgumentExpression(nameof(actual))]
                                       string actualName = "",
                                       [CallerFilePath] string callerFilePath = "",
                                       [CallerMemberName] string callerMemberName = "",
                                       [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.AreEqual(expected, actual, because, fix, expectedName, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that two values are NOT equal using default equality comparison.
        /// </summary>
        /// <typeparam name="T">The type of the values</typeparam>
        /// <param name="expected">The expected value (should differ from actual)</param>
        /// <param name="actual">The actual value</param>
        /// <param name="because">Why these values should differ (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="expectedName">Auto-captured variable name for expected</param>
        /// <param name="actualName">Auto-captured variable name for actual</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when values are equal</exception>
        public void AreNotEqual<T>(T expected,
                                          T actual,
                                          string because,
                                          string fix,
                                          [CallerArgumentExpression(nameof(expected))]
                                          string expectedName = "",
                                          [CallerArgumentExpression(nameof(actual))]
                                          string actualName = "",
                                          [CallerFilePath] string callerFilePath = "",
                                          [CallerMemberName] string callerMemberName = "",
                                          [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.AreNotEqual(expected, actual, because, fix, expectedName, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that two references point to the same object instance.
        /// </summary>
        /// <typeparam name="T">The type of the references</typeparam>
        /// <param name="expected">The expected reference</param>
        /// <param name="actual">The actual reference</param>
        /// <param name="because">Why these references should be the same (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="expectedName">Auto-captured variable name for expected</param>
        /// <param name="actualName">Auto-captured variable name for actual</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when references are not the same</exception>
        public void AreSame<T>(T expected,
                                      T actual,
                                      string because,
                                      string fix,
                                      [CallerArgumentExpression(nameof(expected))]
                                      string expectedName = "",
                                      [CallerArgumentExpression(nameof(actual))]
                                      string actualName = "",
                                      [CallerFilePath] string callerFilePath = "",
                                      [CallerMemberName] string callerMemberName = "",
                                      [CallerLineNumber] int callerLineNumber = 0) where T : class
        {
            TestAssertions.Instance.AreSame(expected, actual, because, fix, expectedName, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that two references do NOT point to the same object instance.
        /// </summary>
        /// <typeparam name="T">The type of the references</typeparam>
        /// <param name="expected">The expected reference (should differ from actual)</param>
        /// <param name="actual">The actual reference</param>
        /// <param name="because">Why these references should differ (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="expectedName">Auto-captured variable name for expected</param>
        /// <param name="actualName">Auto-captured variable name for actual</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when references are the same</exception>
        public void AreNotSame<T>(T expected,
                                         T actual,
                                         string because,
                                         string fix,
                                         [CallerArgumentExpression(nameof(expected))]
                                         string expectedName = "",
                                         [CallerArgumentExpression(nameof(actual))]
                                         string actualName = "",
                                         [CallerFilePath] string callerFilePath = "",
                                         [CallerMemberName] string callerMemberName = "",
                                         [CallerLineNumber] int callerLineNumber = 0) where T : class
        {
            TestAssertions.Instance.AreNotSame(expected, actual, because, fix, expectedName, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }
    }
}