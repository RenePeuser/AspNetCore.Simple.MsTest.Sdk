using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// COLLECTION COUNT assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the collection has the expected count.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="expectedCount">The expected number of elements</param>
        /// <param name="because">Why this count is expected (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when collection count does not match expected</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void HasCount<T>(this Assert _,
                                       int expectedCount,
                                       IEnumerable<T> collection,
                                       string because,
                                       string fix,
                                       [CallerArgumentExpression(nameof(collection))]
                                       string collectionName = "",
                                       [CallerFilePath] string callerFilePath = "",
                                       [CallerMemberName] string callerMemberName = "",
                                       [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionHasCount(expectedCount, collection, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the collection count is within the specified range (inclusive).
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="minCount">The minimum number of elements (inclusive)</param>
        /// <param name="maxCount">The maximum number of elements (inclusive)</param>
        /// <param name="because">Why this range is expected (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when collection count is outside the range</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void HasCountInRange<T>(this Assert _,
                                              IEnumerable<T> collection,
                                              int minCount,
                                              int maxCount,
                                              string because,
                                              string fix,
                                              [CallerArgumentExpression(nameof(collection))]
                                              string collectionName = "",
                                              [CallerFilePath] string callerFilePath = "",
                                              [CallerMemberName] string callerMemberName = "",
                                              [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionHasCountInRange(collection, minCount, maxCount, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the collection has more elements than the specified minimum count.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="minCount">The minimum number of elements (exclusive)</param>
        /// <param name="because">Why this minimum is expected (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when collection count is not greater than minimum</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void HasCountGreaterThan<T>(this Assert _,
                                                  IEnumerable<T> collection,
                                                  int minCount,
                                                  string because,
                                                  string fix,
                                                  [CallerArgumentExpression(nameof(collection))]
                                                  string collectionName = "",
                                                  [CallerFilePath] string callerFilePath = "",
                                                  [CallerMemberName] string callerMemberName = "",
                                                  [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionHasCountGreaterThan(collection, minCount, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
