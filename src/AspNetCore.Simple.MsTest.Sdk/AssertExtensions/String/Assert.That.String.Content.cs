using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// STRING CONTENT assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that a string contains a specific substring.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="text">The text to search in</param>
        /// <param name="substring">The substring to search for</param>
        /// <param name="because">Why this substring should be present (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="comparison">String comparison rules (defaults to Ordinal)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when text does not contain substring</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Contains(this Assert _,
                                    string text,
                                    string substring,
                                    string because,
                                    string fix,
                                    StringComparison comparison = StringComparison.Ordinal,
                                    [CallerArgumentExpression(nameof(text))]
                                    string textName = "",
                                    [CallerFilePath] string callerFilePath = "",
                                    [CallerMemberName] string callerMemberName = "",
                                    [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.Contains(text, substring, because, fix, comparison, textName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that a string does NOT contain a specific substring.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="text">The text to search in</param>
        /// <param name="substring">The substring that should not be present</param>
        /// <param name="because">Why this substring should not be present (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="comparison">String comparison rules (defaults to Ordinal)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when text contains substring</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void DoesNotContain(this Assert _,
                                          string text,
                                          string substring,
                                          string because,
                                          string fix,
                                          StringComparison comparison = StringComparison.Ordinal,
                                          [CallerArgumentExpression(nameof(text))]
                                          string textName = "",
                                          [CallerFilePath] string callerFilePath = "",
                                          [CallerMemberName] string callerMemberName = "",
                                          [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.DoesNotContain(text, substring, because, fix, comparison, textName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that a string starts with a specific prefix.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="text">The text to check</param>
        /// <param name="prefix">The expected prefix</param>
        /// <param name="because">Why this prefix should be present (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="comparison">String comparison rules (defaults to Ordinal)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when text does not start with prefix</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void StartsWith(this Assert _,
                                      string text,
                                      string prefix,
                                      string because,
                                      string fix,
                                      StringComparison comparison = StringComparison.Ordinal,
                                      [CallerArgumentExpression(nameof(text))]
                                      string textName = "",
                                      [CallerFilePath] string callerFilePath = "",
                                      [CallerMemberName] string callerMemberName = "",
                                      [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.StartsWith(text, prefix, because, fix, comparison, textName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that a string ends with a specific suffix.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="text">The text to check</param>
        /// <param name="suffix">The expected suffix</param>
        /// <param name="because">Why this suffix should be present (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="comparison">String comparison rules (defaults to Ordinal)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when text does not end with suffix</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void EndsWith(this Assert _,
                                    string text,
                                    string suffix,
                                    string because,
                                    string fix,
                                    StringComparison comparison = StringComparison.Ordinal,
                                    [CallerArgumentExpression(nameof(text))]
                                    string textName = "",
                                    [CallerFilePath] string callerFilePath = "",
                                    [CallerMemberName] string callerMemberName = "",
                                    [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.EndsWith(text, suffix, because, fix, comparison, textName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
