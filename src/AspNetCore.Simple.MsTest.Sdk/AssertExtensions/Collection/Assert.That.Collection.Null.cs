using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// COLLECTION NULL/EMPTY CHECK assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that the collection is empty (has no elements).
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="because">Why this collection should be empty (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when collection is not empty</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsEmpty<T>(this Assert _,
                                      IEnumerable<T> collection,
                                      string because,
                                      string fix,
                                      [CallerArgumentExpression(nameof(collection))]
                                      string collectionName = "",
                                      [CallerFilePath] string callerFilePath = "",
                                      [CallerMemberName] string callerMemberName = "",
                                      [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionIsEmpty(collection, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the collection is NOT empty (has at least one element).
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="because">Why this collection must not be empty (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when collection is empty</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsNotEmpty<T>(this Assert _,
                                         IEnumerable<T> collection,
                                         string because,
                                         string fix,
                                         [CallerArgumentExpression(nameof(collection))]
                                         string collectionName = "",
                                         [CallerFilePath] string callerFilePath = "",
                                         [CallerMemberName] string callerMemberName = "",
                                         [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionIsNotEmpty(collection, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that the collection is null or empty.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="because">Why this collection should be null or empty (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when collection is neither null nor empty</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void IsNullOrEmpty<T>(this Assert _,
                                            IEnumerable<T>? collection,
                                            string because,
                                            string fix,
                                            [CallerArgumentExpression(nameof(collection))]
                                            string collectionName = "",
                                            [CallerFilePath] string callerFilePath = "",
                                            [CallerMemberName] string callerMemberName = "",
                                            [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionIsNullOrEmpty(collection, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
    }
}
