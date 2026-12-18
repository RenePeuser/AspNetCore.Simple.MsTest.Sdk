namespace Controllers.Xml.TUnit.Test
{
    /// <summary>
    /// Starts the api once for all tests of the assembly (the TUnit counterpart of MSTest's AssemblyInitialize).
    /// </summary>
    public static class ApiHostFixture
    {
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