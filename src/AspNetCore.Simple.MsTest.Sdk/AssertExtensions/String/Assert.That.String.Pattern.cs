using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// STRING PATTERN MATCHING assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the text matches the specified regular expression pattern.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="text">The text to check</param>
        /// <param name="pattern">The regular expression pattern to match</param>
        /// <param name="because">Why this text should match the pattern (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="options">Regular expression options (default: None)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when text does not match the pattern</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Matches(this Assert _,
                                   string? text,
                                   string pattern,
                                   string because,
                                   string fix,
                                   RegexOptions options = RegexOptions.None,
                                   [CallerArgumentExpression(nameof(text))]
                                   string textName = "",
                                   [CallerFilePath] string callerFilePath = "",
                                   [CallerMemberName] string callerMemberName = "",
                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.Matches(text, pattern, because, fix, options, textName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the text does NOT match the specified regular expression pattern.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="text">The text to check</param>
        /// <param name="pattern">The regular expression pattern that should not match</param>
        /// <param name="because">Why this text should not match the pattern (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="options">Regular expression options (default: None)</param>
        /// <param name="textName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when text matches the pattern</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void DoesNotMatch(this Assert _,
                                        string? text,
                                        string pattern,
                                        string because,
                                        string fix,
                                        RegexOptions options = RegexOptions.None,
                                        [CallerArgumentExpression(nameof(text))]
                                        string textName = "",
                                        [CallerFilePath] string callerFilePath = "",
                                        [CallerMemberName] string callerMemberName = "",
                                        [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.DoesNotMatch(text, pattern, because, fix, options, textName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
