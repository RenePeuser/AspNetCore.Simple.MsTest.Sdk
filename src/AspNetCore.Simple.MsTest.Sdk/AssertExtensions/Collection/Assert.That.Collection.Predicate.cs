using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// COLLECTION PREDICATE assertions
    /// </summary>
    public static partial class AssertThat
    {
        /// <summary>
        /// Asserts that all items in the collection satisfy the predicate.
        /// </summary>
        /// <typeparam name="T">The type of items in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="predicate">The predicate that all items must satisfy</param>
        /// <param name="predicateDescription">Human-readable description of the predicate</param>
        /// <param name="because">Why all items must satisfy this predicate (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when not all items satisfy the predicate</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void All<T>(this Assert _,
                                  IEnumerable<T> collection,
                                  Func<T, bool> predicate,
                                  string predicateDescription,
                                  string because,
                                  string fix,
                                  [CallerArgumentExpression(nameof(collection))]
                                  string collectionName = "",
                                  [CallerFilePath] string callerFilePath = "",
                                  [CallerMemberName] string callerMemberName = "",
                                  [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionAll(collection, predicate, predicateDescription, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that at least one item in the collection satisfies the predicate.
        /// </summary>
        /// <typeparam name="T">The type of items in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="predicate">The predicate that at least one item must satisfy</param>
        /// <param name="predicateDescription">Human-readable description of the predicate</param>
        /// <param name="because">Why at least one item must satisfy this predicate (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when no items satisfy the predicate</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Any<T>(this Assert _,
                                  IEnumerable<T> collection,
                                  Func<T, bool> predicate,
                                  string predicateDescription,
                                  string because,
                                  string fix,
                                  [CallerArgumentExpression(nameof(collection))]
                                  string collectionName = "",
                                  [CallerFilePath] string callerFilePath = "",
                                  [CallerMemberName] string callerMemberName = "",
                                  [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionAny(collection, predicate, predicateDescription, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that no items in the collection satisfy the predicate.
        /// </summary>
        /// <typeparam name="T">The type of items in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="predicate">The predicate that no items must satisfy</param>
        /// <param name="predicateDescription">Human-readable description of the predicate</param>
        /// <param name="because">Why no items must satisfy this predicate (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when any items satisfy the predicate</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void None<T>(this Assert _,
                                   IEnumerable<T> collection,
                                   Func<T, bool> predicate,
                                   string predicateDescription,
                                   string because,
                                   string fix,
                                   [CallerArgumentExpression(nameof(collection))]
                                   string collectionName = "",
                                   [CallerFilePath] string callerFilePath = "",
                                   [CallerMemberName] string callerMemberName = "",
                                   [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionNone(collection, predicate, predicateDescription, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }

        /// <summary>
        /// Asserts that exactly one item in the collection satisfies the predicate.
        /// </summary>
        /// <typeparam name="T">The type of items in the collection</typeparam>
        /// <param name="_">Extension point (use Assert.That)</param>
        /// <param name="collection">The collection to check</param>
        /// <param name="predicate">The predicate that exactly one item must satisfy</param>
        /// <param name="predicateDescription">Human-readable description of the predicate</param>
        /// <param name="because">Why exactly one item must satisfy this predicate (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="collectionName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertFailedException">Thrown when zero or multiple items satisfy the predicate</exception>
#pragma warning disable CA1720 // Identifier contains type name - Single is the method name
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Single<T>(this Assert _,
                                     IEnumerable<T> collection,
                                     Func<T, bool> predicate,
                                     string predicateDescription,
                                     string because,
                                     string fix,
                                     [CallerArgumentExpression(nameof(collection))]
                                     string collectionName = "",
                                     [CallerFilePath] string callerFilePath = "",
                                     [CallerMemberName] string callerMemberName = "",
                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.CollectionSingle(collection, predicate, predicateDescription, because, fix, collectionName, callerFilePath, callerMemberName, callerLineNumber, Assembly.GetCallingAssembly());
        }
#pragma warning restore CA1720
    }
}
