using System;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// Reports a failed assertion when no test framework package announced an adapter. Test runners treat it as a
    /// failure of the test like any exception, but only the adapter of a framework produces the native assertion type.
    /// </summary>
    public sealed class TestFailureException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TestFailureException"/> class.
        /// </summary>
        public TestFailureException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TestFailureException"/> class.
        /// </summary>
        /// <param name="message">The rendered failure message.</param>
        public TestFailureException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TestFailureException"/> class.
        /// </summary>
        /// <param name="message">The rendered failure message.</param>
        /// <param name="innerException">The exception that caused this one.</param>
        public TestFailureException(string message,
                                    Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
