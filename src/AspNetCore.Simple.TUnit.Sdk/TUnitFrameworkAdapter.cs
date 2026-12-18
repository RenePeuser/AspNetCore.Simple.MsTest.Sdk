using System;
using global::TUnit.Assertions.Exceptions;

[assembly: TestFrameworkAdapter(typeof(AspNetCore.Simple.TUnit.Sdk.TUnitFrameworkAdapter))]

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// Reports failed assertions of the sdk as TUnit <see cref="AssertionException"/>, so the runner shows the test as
    /// failed and not as errored. Announced on the assembly, found by the core.
    /// </summary>
    internal sealed class TUnitFrameworkAdapter : ITestFrameworkAdapter
    {
        /// <inheritdoc />
        public Exception CreateFailure(string message)
        {
            return new AssertionException(message);
        }

        /// <inheritdoc />
        public bool IsFailure(Exception exception)
        {
            return exception is AssertionException;
        }
    }
}