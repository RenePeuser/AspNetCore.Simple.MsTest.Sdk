using System;
using System.Runtime.CompilerServices;
using TUnit.Assertions.Exceptions;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// RANGE assertions
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Asserts that the value is within the specified range (inclusive).
        /// </summary>
        /// <typeparam name="T">The type of the value (must implement IComparable)</typeparam>
        /// <param name="value">The value to check</param>
        /// <param name="min">The minimum allowed value (inclusive)</param>
        /// <param name="max">The maximum allowed value (inclusive)</param>
        /// <param name="because">Why this value should be in range (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when value is outside the range</exception>
        public void IsInRange<T>(T value,
                                        T min,
                                        T max,
                                        string because,
                                        string fix,
                                        [CallerArgumentExpression(nameof(value))]
                                        string valueName = "",
                                        [CallerFilePath] string callerFilePath = "",
                                        [CallerMemberName] string callerMemberName = "",
                                        [CallerLineNumber] int callerLineNumber = 0) where T : IComparable<T>
        {
            TestAssertions.Instance.IsInRange(value, min, max, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the value is outside the specified range (exclusive).
        /// </summary>
        /// <typeparam name="T">The type of the value (must implement IComparable)</typeparam>
        /// <param name="value">The value to check</param>
        /// <param name="min">The minimum value that should be excluded</param>
        /// <param name="max">The maximum value that should be excluded</param>
        /// <param name="because">Why this value should be out of range (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="valueName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when value is within the range</exception>
        public void IsOutOfRange<T>(T value,
                                           T min,
                                           T max,
                                           string because,
                                           string fix,
                                           [CallerArgumentExpression(nameof(value))]
                                           string valueName = "",
                                           [CallerFilePath] string callerFilePath = "",
                                           [CallerMemberName] string callerMemberName = "",
                                           [CallerLineNumber] int callerLineNumber = 0) where T : IComparable<T>
        {
            TestAssertions.Instance.IsOutOfRange(value, min, max, because, fix, valueName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }
    }
}