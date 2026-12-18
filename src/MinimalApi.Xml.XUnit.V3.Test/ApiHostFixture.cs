using System;
using System.Net.Http;
using MinimalApi.Xml.XUnit.V3.Test;
using Xunit;

[assembly: AssemblyFixture(typeof(ApiHostFixture))]
[assembly: CollectionBehavior(CollectionBehavior.CollectionPerAssembly)]

namespace MinimalApi.Xml.XUnit.V3.Test
{
    /// <summary>
    /// Starts the minimal api once for all tests of the assembly (the xUnit counterpart of MSTest's AssemblyInitialize).
    /// </summary>
    public sealed class ApiHostFixture : IDisposable
    {
        public ApiHostFixture()
        {
            ApiTestBase.AssemblyInitialize();
        }

        public static HttpClient Client => ApiTestBase.SharedClient;

        public void Dispose()
        {
            ApiTestBase.AssemblyCleanup();
        }
    }
}