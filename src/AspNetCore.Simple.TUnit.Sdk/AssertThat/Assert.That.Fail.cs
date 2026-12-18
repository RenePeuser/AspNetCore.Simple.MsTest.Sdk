using System.Runtime.CompilerServices;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// Provides assertion methods with cleaner output compared to standard Assert.Fail().
    /// Throws AssertionException directly without the "Assert.Fail failed." prefix.
    /// </summary>
    public sealed partial class AssertThat
    {
        /// <summary>
        /// Fails the test with the specified message.
        /// Unlike Assert.Fail(), this throws AssertionException directly without additional prefix.
        /// Output: "SNAPSHOT TEST FAILED..." instead of "Assert.Fail failed. SNAPSHOT TEST FAILED..."
        /// </summary>
        /// <param name="message">The error message to display</param>
        public void Fail(string message)
        {
            TestAssertions.Instance.Fail(message);
        }

        /// <summary>
        /// Fails the test with a beautifully formatted JSON type mismatch error (object to array).
        /// Resolves the JsonTypeMismatchOutputBuilder from the central provider of HttpClientAssertExtensions.
        /// </summary>
        /// <param name="expectedResultParameterName">Name of the parameter that contains the expected result</param>
        /// <param name="targetTypeFullName">Full name of the target type</param>
        /// <param name="expectedJson">The expected JSON string</param>
        /// <param name="currentJson">The current/actual JSON string</param>
        /// <param name="sourceFilePath">Auto-captured: source file path</param>
        /// <param name="sourceLineNumber">Auto-captured: source line number</param>
        /// <param name="memberName">Auto-captured: calling member name</param>
        public void FailWithObjectToArrayMismatch(string expectedResultParameterName,
                                                         string targetTypeFullName,
                                                         string expectedJson,
                                                         string currentJson,
                                                         [CallerFilePath] string sourceFilePath = "",
                                                         [CallerLineNumber] int sourceLineNumber = 0,
                                                         [CallerMemberName] string memberName = "")
        {
            TestAssertions.Instance.FailWithObjectToArrayMismatch(expectedResultParameterName, targetTypeFullName, expectedJson, currentJson, sourceFilePath, sourceLineNumber, memberName, _callingAssembly);
        }

        /// <summary>
        /// Fails the test with a beautifully formatted JSON type mismatch error (array to object).
        /// Resolves the JsonTypeMismatchOutputBuilder from the central provider of HttpClientAssertExtensions.
        /// </summary>
        /// <param name="expectedResultParameterName">Name of the parameter that contains the expected result</param>
        /// <param name="targetTypeFullName">Full name of the target type</param>
        /// <param name="expectedJson">The expected JSON string</param>
        /// <param name="currentJson">The current/actual JSON string</param>
        /// <param name="sourceFilePath">Auto-captured: source file path</param>
        /// <param name="sourceLineNumber">Auto-captured: source line number</param>
        /// <param name="memberName">Auto-captured: calling member name</param>
        public void FailWithArrayToObjectMismatch(string expectedResultParameterName,
                                                         string targetTypeFullName,
                                                         string expectedJson,
                                                         string currentJson,
                                                         [CallerFilePath] string sourceFilePath = "",
                                                         [CallerLineNumber] int sourceLineNumber = 0,
                                                         [CallerMemberName] string memberName = "")
        {
            TestAssertions.Instance.FailWithArrayToObjectMismatch(expectedResultParameterName, targetTypeFullName, expectedJson, currentJson, sourceFilePath, sourceLineNumber, memberName, _callingAssembly);
        }
    }
}