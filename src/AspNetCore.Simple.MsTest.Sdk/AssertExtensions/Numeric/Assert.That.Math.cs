using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// MATHEMATICAL PROPERTY assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the integer value is even.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The integer value to check</param>
        /// <param name="because">Why this value should be even (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when value is not even</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsEven(this Assert _,
                                  int value,
                                  string because,
                                  string fix,
                                  [CallerArgumentExpression(nameof(value))]
                                  string valueName = "",
                                  [CallerFilePath] string callerFilePath = "",
                                  [CallerMemberName] string callerMemberName = "",
                                  [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsEven(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the integer value is odd.
        /// </summary>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The integer value to check</param>
        /// <param name="because">Why this value should be odd (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when value is not odd</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsOdd(this Assert _,
                                 int value,
                                 string because,
                                 string fix,
                                 [CallerArgumentExpression(nameof(value))]
                                 string valueName = "",
                                 [CallerFilePath] string callerFilePath = "",
                                 [CallerMemberName] string callerMemberName = "",
                                 [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsOdd(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the value is positive (greater than zero).
        /// </summary>
        /// <typeparam name="T">The type of the value (must be comparable)</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The value to check</param>
        /// <param name="because">Why this value should be positive (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when value is not positive</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsPositive<T>(this Assert _,
                                         T value,
                                         string because,
                                         string fix,
                                         [CallerArgumentExpression(nameof(value))]
                                         string valueName = "",
                                         [CallerFilePath] string callerFilePath = "",
                                         [CallerMemberName] string callerMemberName = "",
                                         [CallerLineNumber] int callerLineNumber = 0) where T : IComparable<T>
        {
            TestAssertions.Instance.IsPositive(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the value is negative (less than zero).
        /// </summary>
        /// <typeparam name="T">The type of the value (must be comparable)</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The value to check</param>
        /// <param name="because">Why this value should be negative (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when value is not negative</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsNegative<T>(this Assert _,
                                         T value,
                                         string because,
                                         string fix,
                                         [CallerArgumentExpression(nameof(value))]
                                         string valueName = "",
                                         [CallerFilePath] string callerFilePath = "",
                                         [CallerMemberName] string callerMemberName = "",
                                         [CallerLineNumber] int callerLineNumber = 0) where T : IComparable<T>
        {
            TestAssertions.Instance.IsNegative(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the value is zero.
        /// </summary>
        /// <typeparam name="T">The type of the value (must be comparable)</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="value">The value to check</param>
        /// <param name="because">Why this value should be zero (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when value is not zero</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsZero<T>(this Assert _,
                                     T value,
                                     string because,
                                     string fix,
                                     [CallerArgumentExpression(nameof(value))]
                                     string valueName = "",
                                     [CallerFilePath] string callerFilePath = "",
                                     [CallerMemberName] string callerMemberName = "",
                                     [CallerLineNumber] int callerLineNumber = 0) where T : IComparable<T>
        {
            TestAssertions.Instance.IsZero(value, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
