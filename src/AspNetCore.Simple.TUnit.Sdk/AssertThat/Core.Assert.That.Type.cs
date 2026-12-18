using System.Runtime.CompilerServices;
using TUnit.Assertions.Exceptions;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// TYPE CHECK assertions
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Asserts that the object is of the specified type (exact match).
        /// </summary>
        /// <typeparam name="TExpected">The expected type</typeparam>
        /// <param name="obj">The object to check</param>
        /// <param name="because">Why this type check is important (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="objName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when object is not of expected type</exception>
        public void IsOfType<TExpected>(object? obj,
                                               string because,
                                               string fix,
                                               [CallerArgumentExpression(nameof(obj))]
                                               string objName = "",
                                               [CallerFilePath] string callerFilePath = "",
                                               [CallerMemberName] string callerMemberName = "",
                                               [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsOfType<TExpected>(obj, because, fix, objName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the object is NOT of the specified type (exact match).
        /// </summary>
        /// <typeparam name="TNotExpected">The type that should not match</typeparam>
        /// <param name="obj">The object to check</param>
        /// <param name="because">Why this type check is important (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="objName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when object is of the specified type</exception>
        public void IsNotOfType<TNotExpected>(object? obj,
                                                     string because,
                                                     string fix,
                                                     [CallerArgumentExpression(nameof(obj))]
                                                     string objName = "",
                                                     [CallerFilePath] string callerFilePath = "",
                                                     [CallerMemberName] string callerMemberName = "",
                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsNotOfType<TNotExpected>(obj, because, fix, objName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the object is assignable to the specified type (including inheritance and interface implementation).
        /// </summary>
        /// <typeparam name="TExpected">The expected base type or interface</typeparam>
        /// <param name="obj">The object to check</param>
        /// <param name="because">Why this type check is important (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="objName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when object is not assignable to expected type</exception>
        public void IsAssignableTo<TExpected>(object? obj,
                                                     string because,
                                                     string fix,
                                                     [CallerArgumentExpression(nameof(obj))]
                                                     string objName = "",
                                                     [CallerFilePath] string callerFilePath = "",
                                                     [CallerMemberName] string callerMemberName = "",
                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsAssignableTo<TExpected>(obj, because, fix, objName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }

        /// <summary>
        /// Asserts that the object is NOT assignable to the specified type - neither that type nor
        /// anything deriving from or implementing it.
        /// A null object passes: null is not an instance of anything.
        /// </summary>
        /// <typeparam name="TNotExpected">The type the object must not be assignable to</typeparam>
        /// <param name="obj">The object to check</param>
        /// <param name="because">Why this object must not be of that type (context)</param>
        /// <param name="fix">How to fix if assertion fails (guidance)</param>
        /// <param name="objName">Auto-captured variable name</param>
        /// <param name="callerFilePath">Auto-captured file path</param>
        /// <param name="callerMemberName">Auto-captured method name</param>
        /// <param name="callerLineNumber">Auto-captured line number</param>
        /// <exception cref="AssertionException">Thrown when object is assignable to the type</exception>
        public void IsNotAssignableTo<TNotExpected>(object? obj,
                                                           string because,
                                                           string fix,
                                                           [CallerArgumentExpression(nameof(obj))]
                                                           string objName = "",
                                                           [CallerFilePath] string callerFilePath = "",
                                                           [CallerMemberName] string callerMemberName = "",
                                                           [CallerLineNumber] int callerLineNumber = 0)
        {
            TestAssertions.Instance.IsNotAssignableTo<TNotExpected>(obj, because, fix, objName, callerFilePath, callerMemberName, callerLineNumber, _callingAssembly);
        }
    }
}