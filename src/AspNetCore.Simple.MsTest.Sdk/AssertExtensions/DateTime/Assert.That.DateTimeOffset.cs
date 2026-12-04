using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// DATETIMEOFFSET assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the actual DateTimeOffset is after the expected DateTimeOffset.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The actual DateTimeOffset value</param>
        /// <param name="expected">The expected DateTimeOffset to compare against</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when actual is not after expected</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsAfter(this Assert _,
                                   DateTimeOffset actual,
                                   DateTimeOffset expected,
                                   string because,
                                   string fix,
                                   [CallerArgumentExpression(nameof(actual))]
                                   string actualName = "",
                                   [CallerFilePath] string callerFilePath = "",
                                   [CallerMemberName] string callerMemberName = "",
                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsAfter(actual, expected, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the actual DateTimeOffset is before the expected DateTimeOffset.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The actual DateTimeOffset value</param>
        /// <param name="expected">The expected DateTimeOffset to compare against</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when actual is not before expected</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsBefore(this Assert _,
                                    DateTimeOffset actual,
                                    DateTimeOffset expected,
                                    string because,
                                    string fix,
                                    [CallerArgumentExpression(nameof(actual))]
                                    string actualName = "",
                                    [CallerFilePath] string callerFilePath = "",
                                    [CallerMemberName] string callerMemberName = "",
                                    [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsBefore(actual, expected, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the actual DateTimeOffset is within the specified range (inclusive).
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The actual DateTimeOffset value</param>
        /// <param name="start">The start of the range (inclusive)</param>
        /// <param name="end">The end of the range (inclusive)</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when actual is not within the range</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsInRange(this Assert _,
                                     DateTimeOffset actual,
                                     DateTimeOffset start,
                                     DateTimeOffset end,
                                     string because,
                                     string fix,
                                     [CallerArgumentExpression(nameof(actual))]
                                     string actualName = "",
                                     [CallerFilePath] string callerFilePath = "",
                                     [CallerMemberName] string callerMemberName = "",
                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsInRange(actual, start, end, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the actual DateTimeOffset is close to the expected DateTimeOffset within the specified tolerance.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The actual DateTimeOffset value</param>
        /// <param name="expected">The expected DateTimeOffset value</param>
        /// <param name="tolerance">The allowed time difference</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when actual is not within tolerance of expected</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsCloseTo(this Assert _,
                                     DateTimeOffset actual,
                                     DateTimeOffset expected,
                                     TimeSpan tolerance,
                                     string because,
                                     string fix,
                                     [CallerArgumentExpression(nameof(actual))]
                                     string actualName = "",
                                     [CallerFilePath] string callerFilePath = "",
                                     [CallerMemberName] string callerMemberName = "",
                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsCloseTo(actual, expected, tolerance, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the DateTimeOffset has the specified UTC offset.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The DateTimeOffset value to check</param>
        /// <param name="expectedOffset">The expected UTC offset</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when offset does not match</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void HasOffset(this Assert _,
                                     DateTimeOffset actual,
                                     TimeSpan expectedOffset,
                                     string because,
                                     string fix,
                                     [CallerArgumentExpression(nameof(actual))]
                                     string actualName = "",
                                     [CallerFilePath] string callerFilePath = "",
                                     [CallerMemberName] string callerMemberName = "",
                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.HasOffset(actual, expectedOffset, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the DateTimeOffset has UTC offset (offset = 00:00).
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The DateTimeOffset value to check</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when offset is not UTC</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsUtc(this Assert _,
                                 DateTimeOffset actual,
                                 string because,
                                 string fix,
                                 [CallerArgumentExpression(nameof(actual))]
                                 string actualName = "",
                                 [CallerFilePath] string callerFilePath = "",
                                 [CallerMemberName] string callerMemberName = "",
                                 [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsUtc(actual, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the DateTimeOffset has local timezone offset.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The DateTimeOffset value to check</param>
        /// <param name="because">Why this assertion exists (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when offset is not local</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsLocal(this Assert _,
                                   DateTimeOffset actual,
                                   string because,
                                   string fix,
                                   [CallerArgumentExpression(nameof(actual))]
                                   string actualName = "",
                                   [CallerFilePath] string callerFilePath = "",
                                   [CallerMemberName] string callerMemberName = "",
                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsLocal(actual, because, fix, actualName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
