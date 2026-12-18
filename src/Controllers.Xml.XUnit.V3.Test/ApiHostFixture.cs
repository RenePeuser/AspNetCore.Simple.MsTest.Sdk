using System;
using Controllers.Xml.XUnit.V3.Test;
using Xunit;

[assembly: AssemblyFixture(typeof(ApiHostFixture))]

namespace Controllers.Xml.XUnit.V3.Test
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
}