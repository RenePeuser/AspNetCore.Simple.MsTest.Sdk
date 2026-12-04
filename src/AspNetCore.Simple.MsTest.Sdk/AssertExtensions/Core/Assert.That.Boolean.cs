using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// BOOLEAN assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the condition is true.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="condition">The condition to check</param>
        /// <param name="because">Why this condition should be true (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="conditionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when condition is false</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsTrue(this Assert _,
                                  bool condition,
                                  string because,
                                  string fix,
                                  [CallerArgumentExpression(nameof(condition))]
                                  string conditionName = "",
                                  [CallerFilePath] string callerFilePath = "",
                                  [CallerMemberName] string callerMemberName = "",
                                  [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsTrue(condition, because, fix, conditionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the condition is false.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="condition">The condition to check</param>
        /// <param name="because">Why this condition should be false (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="conditionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when condition is true</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsFalse(this Assert _,
                                   bool condition,
                                   string because,
                                   string fix,
                                   [CallerArgumentExpression(nameof(condition))]
                                   string conditionName = "",
                                   [CallerFilePath] string callerFilePath = "",
                                   [CallerMemberName] string callerMemberName = "",
                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsFalse(condition, because, fix, conditionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

    }
}