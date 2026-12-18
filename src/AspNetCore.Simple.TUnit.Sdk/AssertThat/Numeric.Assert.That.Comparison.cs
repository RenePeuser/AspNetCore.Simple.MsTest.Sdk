using System;
using System.Runtime.CompilerServices;
using TUnit.Assertions.Exceptions;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// NUMERIC COMPARISON assertions
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Asserts that the value is greater than the threshold.
        /// </summary>
        /// <typeparam name="T">The type of the value (must implement IComparable)</typeparam>
        /// <param name="value">The value to check</param>
        /// <param name="threshold">The threshold value</param>
        /// <param name="because">Why this comparison exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when value is not greater than threshold</exception>
        public void IsGreaterThan<T>(T value,
                                            T threshold,
                                            string because,
                                            string fix,
                                            [CallerArgumentExpression(nameof(value))]
                                            string valueName = "",
                                            [CallerFilePath] string callerFilePath = "",
                                            [CallerMemberName] string callerMemberName = "",
                                            [CallerLineNumber] int callerLineNumber = 0) where T : IComparable<T>
        {
            TestAssertions.Instance.IsGreaterThan(value, threshold, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the value is greater than or equal to the threshold.
        /// </summary>
        /// <typeparam name="T">The type of the value (must implement IComparable)</typeparam>
        /// <param name="value">The value to check</param>
        /// <param name="threshold">The threshold value</param>
        /// <param name="because">Why this comparison exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when value is not greater than or equal to threshold</exception>
        public void IsGreaterThanOrEqual<T>(T value,
                                                   T threshold,
                                                   string because,
                                                   string fix,
                                                   [CallerArgumentExpression(nameof(value))]
                                                   string valueName = "",
                                                   [CallerFilePath] string callerFilePath = "",
                                                   [CallerMemberName] string callerMemberName = "",
                                                   [CallerLineNumber] int callerLineNumber = 0) where T : IComparable<T>
        {
            TestAssertions.Instance.IsGreaterThanOrEqual(value, threshold, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the value is less than the threshold.
        /// </summary>
        /// <typeparam name="T">The type of the value (must implement IComparable)</typeparam>
        /// <param name="value">The value to check</param>
        /// <param name="threshold">The threshold value</param>
        /// <param name="because">Why this comparison exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when value is not less than threshold</exception>
        public void IsLessThan<T>(T value,
                                         T threshold,
                                         string because,
                                         string fix,
                                         [CallerArgumentExpression(nameof(value))]
                                         string valueName = "",
                                         [CallerFilePath] string callerFilePath = "",
                                         [CallerMemberName] string callerMemberName = "",
                                         [CallerLineNumber] int callerLineNumber = 0) where T : IComparable<T>
        {
            TestAssertions.Instance.IsLessThan(value, threshold, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the value is less than or equal to the threshold.
        /// </summary>
        /// <typeparam name="T">The type of the value (must implement IComparable)</typeparam>
        /// <param name="value">The value to check</param>
        /// <param name="threshold">The threshold value</param>
        /// <param name="because">Why this comparison exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when value is not less than or equal to threshold</exception>
        public void IsLessThanOrEqual<T>(T value,
                                                T threshold,
                                                string because,
                                                string fix,
                                                [CallerArgumentExpression(nameof(value))]
                                                string valueName = "",
                                                [CallerFilePath] string callerFilePath = "",
                                                [CallerMemberName] string callerMemberName = "",
                                                [CallerLineNumber] int callerLineNumber = 0) where T : IComparable<T>
        {
            TestAssertions.Instance.IsLessThanOrEqual(value, threshold, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }
    }
}