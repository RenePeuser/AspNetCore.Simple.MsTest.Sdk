using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// NUMERIC TOLERANCE assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the actual double value is within tolerance of the expected value.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The actual value</param>
        /// <param name="expected">The expected value</param>
        /// <param name="tolerance">The maximum allowed difference</param>
        /// <param name="because">Why this value should be close to expected (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when actual value is not within tolerance of expected</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsCloseTo(this Assert _,
                                     double actual,
                                     double expected,
                                     double tolerance,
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
        /// Asserts that the actual decimal value is within tolerance of the expected value.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The actual value</param>
        /// <param name="expected">The expected value</param>
        /// <param name="tolerance">The maximum allowed difference</param>
        /// <param name="because">Why this value should be close to expected (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when actual value is not within tolerance of expected</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsCloseTo(this Assert _,
                                     decimal actual,
                                     decimal expected,
                                     decimal tolerance,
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
        /// Asserts that the actual float value is within tolerance of the expected value.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="actual">The actual value</param>
        /// <param name="expected">The expected value</param>
        /// <param name="tolerance">The maximum allowed difference</param>
        /// <param name="because">Why this value should be close to expected (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="actualName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when actual value is not within tolerance of expected</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsCloseTo(this Assert _,
                                     float actual,
                                     float expected,
                                     float tolerance,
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
    }
}
