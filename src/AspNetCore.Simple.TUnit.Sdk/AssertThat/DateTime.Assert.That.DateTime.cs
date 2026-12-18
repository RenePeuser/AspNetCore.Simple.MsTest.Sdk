using System;
using System.Runtime.CompilerServices;
using TUnit.Assertions.Exceptions;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// DATETIME assertions
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Asserts that the actual DateTime is after the expected DateTime.
        /// </summary>
        /// <param name="actual">The actual DateTime value</param>
        /// <param name="expected">The expected DateTime to compare against</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when actual is not after expected</exception>
        public void IsAfter(DateTime actual,
                                   DateTime expected,
                                   string because,
                                   string fix,
                                   [CallerArgumentExpression(nameof(actual))]
                                   string actualName = "",
                                   [CallerFilePath] string callerFilePath = "",
                                   [CallerMemberName] string callerMemberName = "",
                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsAfter(actual, expected, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the actual DateTime is before the expected DateTime.
        /// </summary>
        /// <param name="actual">The actual DateTime value</param>
        /// <param name="expected">The expected DateTime to compare against</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when actual is not before expected</exception>
        public void IsBefore(DateTime actual,
                                    DateTime expected,
                                    string because,
                                    string fix,
                                    [CallerArgumentExpression(nameof(actual))]
                                    string actualName = "",
                                    [CallerFilePath] string callerFilePath = "",
                                    [CallerMemberName] string callerMemberName = "",
                                    [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsBefore(actual, expected, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the actual DateTime is within the specified range (inclusive).
        /// </summary>
        /// <param name="actual">The actual DateTime value</param>
        /// <param name="start">The start of the range (inclusive)</param>
        /// <param name="end">The end of the range (inclusive)</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when actual is not within the range</exception>
        public void IsInRange(DateTime actual,
                                     DateTime start,
                                     DateTime end,
                                     string because,
                                     string fix,
                                     [CallerArgumentExpression(nameof(actual))]
                                     string actualName = "",
                                     [CallerFilePath] string callerFilePath = "",
                                     [CallerMemberName] string callerMemberName = "",
                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsInRange(actual, start, end, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the actual DateTime is close to the expected DateTime within the specified tolerance.
        /// </summary>
        /// <param name="actual">The actual DateTime value</param>
        /// <param name="expected">The expected DateTime value</param>
        /// <param name="tolerance">The allowed time difference</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when actual is not within tolerance of expected</exception>
        public void IsCloseTo(DateTime actual,
                                     DateTime expected,
                                     TimeSpan tolerance,
                                     string because,
                                     string fix,
                                     [CallerArgumentExpression(nameof(actual))]
                                     string actualName = "",
                                     [CallerFilePath] string callerFilePath = "",
                                     [CallerMemberName] string callerMemberName = "",
                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsCloseTo(actual, expected, tolerance, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the DateTime has DateTimeKind.Utc.
        /// </summary>
        /// <param name="actual">The DateTime value to check</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when DateTime is not UTC</exception>
        public void IsUtc(DateTime actual,
                                 string because,
                                 string fix,
                                 [CallerArgumentExpression(nameof(actual))]
                                 string actualName = "",
                                 [CallerFilePath] string callerFilePath = "",
                                 [CallerMemberName] string callerMemberName = "",
                                 [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsUtc(actual, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the DateTime has DateTimeKind.Local.
        /// </summary>
        /// <param name="actual">The DateTime value to check</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when DateTime is not Local</exception>
        public void IsLocal(DateTime actual,
                                   string because,
                                   string fix,
                                   [CallerArgumentExpression(nameof(actual))]
                                   string actualName = "",
                                   [CallerFilePath] string callerFilePath = "",
                                   [CallerMemberName] string callerMemberName = "",
                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsLocal(actual, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the DateTime has DateTimeKind.Unspecified.
        /// </summary>
        /// <param name="actual">The DateTime value to check</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when DateTime is not Unspecified</exception>
        public void IsUnspecified(DateTime actual,
                                         string because,
                                         string fix,
                                         [CallerArgumentExpression(nameof(actual))]
                                         string actualName = "",
                                         [CallerFilePath] string callerFilePath = "",
                                         [CallerMemberName] string callerMemberName = "",
                                         [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsUnspecified(actual, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }
    }
}