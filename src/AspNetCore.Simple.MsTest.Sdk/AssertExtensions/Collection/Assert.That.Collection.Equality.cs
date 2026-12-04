using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// COLLECTION EQUALITY assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that two collections are equal (same elements in the same order).
        /// </summary>
        /// <typeparam name="T">The type of elements in the collections</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="expected">The expected collection</param>
        /// <param name="actual">The actual collection</param>
        /// <param name="because">Why these collections should be equal (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="expectedName">Auto-captured expected variable name</param>
        /// <param name="actualName">Auto-captured actual variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when collections are not equal</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AreEqual<T>(this Assert _,
                                       IEnumerable<T> expected,
                                       IEnumerable<T> actual,
                                       string because,
                                       string fix,
                                       [CallerArgumentExpression(nameof(expected))]
                                       string expectedName = "",
                                       [CallerArgumentExpression(nameof(actual))]
                                       string actualName = "",
                                       [CallerFilePath] string callerFilePath = "",
                                       [CallerMemberName] string callerMemberName = "",
                                       [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionAreEqual(expected, actual, because, fix, expectedName, actualName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that two collections are equivalent (same elements, order doesn't matter).
        /// </summary>
        /// <typeparam name="T">The type of elements in the collections</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="expected">The expected collection</param>
        /// <param name="actual">The actual collection</param>
        /// <param name="because">Why these collections should be equivalent (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="expectedName">Auto-captured expected variable name</param>
        /// <param name="actualName">Auto-captured actual variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when collections are not equivalent</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AreEquivalent<T>(this Assert _,
                                            IEnumerable<T> expected,
                                            IEnumerable<T> actual,
                                            string because,
                                            string fix,
                                            [CallerArgumentExpression(nameof(expected))]
                                            string expectedName = "",
                                            [CallerArgumentExpression(nameof(actual))]
                                            string actualName = "",
                                            [CallerFilePath] string callerFilePath = "",
                                            [CallerMemberName] string callerMemberName = "",
                                            [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionAreEquivalent(expected, actual, because, fix, expectedName, actualName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
