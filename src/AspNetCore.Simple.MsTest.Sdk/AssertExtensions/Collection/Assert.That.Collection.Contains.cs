using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// COLLECTION CONTAINS assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the collection contains the specified item.
        /// </summary>
        /// <typeparam name="T">The type of the collection elements</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="item">The item that should be in the collection</param>
        /// <param name="because">Why this item should be in the collection (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured collection variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when the collection does not contain the item</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Contains<T>(this Assert _,
                                       IEnumerable<T> collection,
                                       T item,
                                       string because,
                                       string fix,
                                       [CallerArgumentExpression(nameof(collection))]
                                       string collectionName = "",
                                       [CallerFilePath] string callerFilePath = "",
                                       [CallerMemberName] string callerMemberName = "",
                                       [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionContains(collection, item, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the collection does NOT contain the specified item.
        /// </summary>
        /// <typeparam name="T">The type of the collection elements</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="item">The item that should NOT be in the collection</param>
        /// <param name="because">Why this item should not be in the collection (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured collection variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when the collection contains the item</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void DoesNotContain<T>(this Assert _,
                                             IEnumerable<T> collection,
                                             T item,
                                             string because,
                                             string fix,
                                             [CallerArgumentExpression(nameof(collection))]
                                             string collectionName = "",
                                             [CallerFilePath] string callerFilePath = "",
                                             [CallerMemberName] string callerMemberName = "",
                                             [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionDoesNotContain(collection, item, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the collection contains all of the specified items.
        /// </summary>
        /// <typeparam name="T">The type of the collection elements</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="items">The items that should all be in the collection</param>
        /// <param name="because">Why all these items should be in the collection (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured collection variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when the collection does not contain all items</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void ContainsAll<T>(this Assert _,
                                          IEnumerable<T> collection,
                                          IEnumerable<T> items,
                                          string because,
                                          string fix,
                                          [CallerArgumentExpression(nameof(collection))]
                                          string collectionName = "",
                                          [CallerFilePath] string callerFilePath = "",
                                          [CallerMemberName] string callerMemberName = "",
                                          [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionContainsAll(collection, items, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the collection contains at least one of the specified items.
        /// </summary>
        /// <typeparam name="T">The type of the collection elements</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="items">The items, at least one of which should be in the collection</param>
        /// <param name="because">Why at least one of these items should be in the collection (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured collection variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when the collection contains none of the items</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void ContainsAny<T>(this Assert _,
                                          IEnumerable<T> collection,
                                          IEnumerable<T> items,
                                          string because,
                                          string fix,
                                          [CallerArgumentExpression(nameof(collection))]
                                          string collectionName = "",
                                          [CallerFilePath] string callerFilePath = "",
                                          [CallerMemberName] string callerMemberName = "",
                                          [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionContainsAny(collection, items, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
