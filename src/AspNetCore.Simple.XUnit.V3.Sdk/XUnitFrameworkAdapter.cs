using System;
using Xunit.Sdk;

[assembly: TestFrameworkAdapter(typeof(AspNetCore.Simple.XUnit.V3.Sdk.XUnitFrameworkAdapter))]

namespace AspNetCore.Simple.XUnit.V3.Sdk
{
    /// <summary>
    /// Reports failed assertions of the sdk as xUnit <see cref="XunitException"/>, so the runner shows the test as
    /// failed and not as errored. Announced on the assembly, found by the core.
    /// </summary>
    internal sealed class XUnitFrameworkAdapter : ITestFrameworkAdapter
    {
        /// <inheritdoc />
        public Exception CreateFailure(string message)
        {
            return new XunitException(message);
        }

        /// <inheritdoc />
        public bool IsFailure(Exception exception)
        {
            return exception is XunitException;
        }
    }
}