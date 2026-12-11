using System;
using Controllers.XUnit.V3.Test;
using Xunit;

[assembly: AssemblyFixture(typeof(ApiHostFixture))]

namespace Controllers.XUnit.V3.Test
{
    /// <summary>
    /// Starts the api once for all tests of the assembly (the xUnit counterpart of MSTest's AssemblyInitialize).
    /// </summary>
    public sealed class ApiHostFixture : IDisposable
    {
        public ApiHostFixture()
        {
            ApiTestBase.AssemblyInitialize();
        }

        public void Dispose()
        {
            ApiTestBase.AssemblyCleanup();
        }
    }

    /// <summary>The xUnit counterpart of MSTest's <c>[DoNotParallelize]</c>: classes in this collection run alone.</summary>
    [CollectionDefinition("NonParallel", DisableParallelization = true)]
    public sealed class NonParallelCollection;
}