using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// NULL CHECK assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the value is null.
        /// </summary>
        /// <typeparam name="T">The type of the value</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The value to check</param>
        /// <param name="because">Why this value should be null (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when value is not null</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsNull<T>(this Assert _,
                                     T? value,
                                     string because,
                                     string fix,
                                     [CallerArgumentExpression(nameof(value))]
                                     string valueName = "",
                                     [CallerFilePath] string callerFilePath = "",
                                     [CallerMemberName] string callerMemberName = "",
                                     [CallerLineNumber] int callerLineNumber = 0) where T : class
        {
            TestAssertions.Instance.IsNull<T>(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the value is NOT null.
        /// </summary>
        /// <typeparam name="T">The type of the value</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The value to check</param>
        /// <param name="because">Why this value must not be null (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when value is null</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsNotNull<T>(this Assert _,
                                        [NotNull] T? value,
                                        string because,
                                        string fix,
                                        [CallerArgumentExpression(nameof(value))]
                                        string valueName = "",
                                        [CallerFilePath] string callerFilePath = "",
                                        [CallerMemberName] string callerMemberName = "",
                                        [CallerLineNumber] int callerLineNumber = 0) where T : class
        {
            TestAssertions.Instance.IsNotNull<T>(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}