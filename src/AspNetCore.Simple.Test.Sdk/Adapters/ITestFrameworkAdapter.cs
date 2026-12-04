using System;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// The seam between the framework-neutral core and one test framework. The package of a test framework
    /// implements it once and announces it with <see cref="TestFrameworkAdapterAttribute"/>; the core then reports a
    /// failed assertion with the native exception of that framework, so the runner shows a failure instead of an error.
    /// </summary>
    public interface ITestFrameworkAdapter
    {
        /// <summary>
        /// Creates the exception that reports a failed assertion in the test framework.
        /// </summary>
        /// <param name="message">The already rendered failure message, to be used unchanged.</param>
        /// <returns>The native assertion exception of the framework.</returns>
        Exception CreateFailure(string message);

        /// <summary>
        /// Tells whether the exception is an assertion failure of the test framework that has to pass through untouched.
        /// </summary>
        /// <param name="exception">The exception to inspect.</param>
        /// <returns><c>true</c> when the exception is an assertion failure of the framework.</returns>
        bool IsFailure(Exception exception);
    }
}
