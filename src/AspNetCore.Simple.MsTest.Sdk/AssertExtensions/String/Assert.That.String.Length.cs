using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// STRING LENGTH assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the string has the expected length.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="text">The string to check</param>
        /// <param name="expectedLength">The expected length of the string</param>
        /// <param name="because">Why this length is expected (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when string length does not match expected length</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void HasLength(this Assert _,
                                     string? text,
                                     int expectedLength,
                                     string because,
                                     string fix,
                                     [CallerArgumentExpression(nameof(text))]
                                     string textName = "",
                                     [CallerFilePath] string callerFilePath = "",
                                     [CallerMemberName] string callerMemberName = "",
                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.HasLength(text, expectedLength, because, fix, textName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the string length is within the specified range (inclusive).
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="text">The string to check</param>
        /// <param name="minLength">The minimum allowed length (inclusive)</param>
        /// <param name="maxLength">The maximum allowed length (inclusive)</param>
        /// <param name="because">Why this length range is expected (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when string length is outside the specified range</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void HasLengthInRange(this Assert _,
                                            string? text,
                                            int minLength,
                                            int maxLength,
                                            string because,
                                            string fix,
                                            [CallerArgumentExpression(nameof(text))]
                                            string textName = "",
                                            [CallerFilePath] string callerFilePath = "",
                                            [CallerMemberName] string callerMemberName = "",
                                            [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.HasLengthInRange(text, minLength, maxLength, because, fix, textName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
