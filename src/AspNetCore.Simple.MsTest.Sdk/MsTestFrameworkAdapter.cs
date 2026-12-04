using System;
using AspNetCore.Simple.Test.Sdk;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: TestFrameworkAdapter(typeof(AspNetCore.Simple.MsTest.Sdk.MsTestFrameworkAdapter))]

namespace AspNetCore.Simple.MsTest.Sdk
{
    /// <summary>
    /// Reports failed assertions of the sdk as MSTest <see cref="AssertFailedException"/>, so the runner shows
    /// the test as failed and not as errored. Announced on the assembly, found by the core.
    /// </summary>
    internal sealed class MsTestFrameworkAdapter : ITestFrameworkAdapter
    {
        /// <inheritdoc />
        public Exception CreateFailure(string message)
        {
            return new AssertFailedException(message);
        }

        /// <inheritdoc />
        public bool IsFailure(Exception exception)
        {
            return exception is AssertFailedException;
        }
    }
}
