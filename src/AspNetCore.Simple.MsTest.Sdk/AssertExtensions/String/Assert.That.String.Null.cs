using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// STRING NULL/EMPTY/WHITESPACE assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the string is null or empty.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The string to check</param>
        /// <param name="because">Why this string should be null or empty (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when string is not null or empty</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsNullOrEmpty(this Assert _,
                                         string? value,
                                         string because,
                                         string fix,
                                         [CallerArgumentExpression(nameof(value))]
                                         string valueName = "",
                                         [CallerFilePath] string callerFilePath = "",
                                         [CallerMemberName] string callerMemberName = "",
                                         [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsNullOrEmpty(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the string is NOT null or empty.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The string to check</param>
        /// <param name="because">Why this string must not be null or empty (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when string is null or empty</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsNotNullOrEmpty(this Assert _,
                                            string? value,
                                            string because,
                                            string fix,
                                            [CallerArgumentExpression(nameof(value))]
                                            string valueName = "",
                                            [CallerFilePath] string callerFilePath = "",
                                            [CallerMemberName] string callerMemberName = "",
                                            [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsNotNullOrEmpty(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the string is null or whitespace.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The string to check</param>
        /// <param name="because">Why this string should be null or whitespace (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when string is not null or whitespace</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsNullOrWhiteSpace(this Assert _,
                                              string? value,
                                              string because,
                                              string fix,
                                              [CallerArgumentExpression(nameof(value))]
                                              string valueName = "",
                                              [CallerFilePath] string callerFilePath = "",
                                              [CallerMemberName] string callerMemberName = "",
                                              [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsNullOrWhiteSpace(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the string is NOT null or whitespace.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The string to check</param>
        /// <param name="because">Why this string must not be null or whitespace (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when string is null or whitespace</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsNotNullOrWhiteSpace(this Assert _,
                                                 string? value,
                                                 string because,
                                                 string fix,
                                                 [CallerArgumentExpression(nameof(value))]
                                                 string valueName = "",
                                                 [CallerFilePath] string callerFilePath = "",
                                                 [CallerMemberName] string callerMemberName = "",
                                                 [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsNotNullOrWhiteSpace(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
