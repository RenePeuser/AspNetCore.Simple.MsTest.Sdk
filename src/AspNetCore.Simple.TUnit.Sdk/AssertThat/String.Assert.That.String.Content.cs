using System;
using System.Runtime.CompilerServices;
using TUnit.Assertions.Exceptions;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// STRING CONTENT assertions
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Asserts that a string contains a specific substring.
        /// </summary>
        /// <param name="text">The text to search in</param>
        /// <param name="substring">The substring to search for</param>
        /// <param name="because">Why this substring should be present (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="comparison">String comparison rules (defaults to Ordinal)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when text does not contain substring</exception>
        public void Contains(string text,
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
            TestAssertions.Instance.Contains(text, substring, because, fix, comparison, textName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that a string does NOT contain a specific substring.
        /// </summary>
        /// <param name="text">The text to search in</param>
        /// <param name="substring">The substring that should not be present</param>
        /// <param name="because">Why this substring should not be present (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="comparison">String comparison rules (defaults to Ordinal)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when text contains substring</exception>
        public void DoesNotContain(string text,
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
            TestAssertions.Instance.DoesNotContain(text, substring, because, fix, comparison, textName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that a string starts with a specific prefix.
        /// </summary>
        /// <param name="text">The text to check</param>
        /// <param name="prefix">The expected prefix</param>
        /// <param name="because">Why this prefix should be present (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="comparison">String comparison rules (defaults to Ordinal)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when text does not start with prefix</exception>
        public void StartsWith(string text,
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
            TestAssertions.Instance.StartsWith(text, prefix, because, fix, comparison, textName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that a string ends with a specific suffix.
        /// </summary>
        /// <param name="text">The text to check</param>
        /// <param name="suffix">The expected suffix</param>
        /// <param name="because">Why this suffix should be present (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="comparison">String comparison rules (defaults to Ordinal)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when text does not end with suffix</exception>
        public void EndsWith(string text,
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
            TestAssertions.Instance.EndsWith(text, suffix, because, fix, comparison, textName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }
    }
}