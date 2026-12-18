using System.Net.Http;

[assembly: NotInParallel]

namespace MinimalApi.Xml.TUnit.Test
{
    /// <summary>
    /// Starts the minimal api once for all tests of the assembly (the TUnit counterpart of MSTest's AssemblyInitialize).
    /// </summary>
    public static class ApiHostFixture
    {
        public static HttpClient Client => ApiTestBase.SharedClient;

        [Before(Assembly)]
        public static void Start(AssemblyHookContext context)
        {
            ApiTestBase.AssemblyInitialize();
        }

        [After(Assembly)]
        public static void Stop(AssemblyHookContext context)
        {
            ApiTestBase.AssemblyCleanup();
        }
    }
}