using System;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.XUnit.V3.Test.Api.Persons.V1.Shared;

namespace MinimalApi.Xml.XUnit.V3.Test
{
    public abstract class ApiTestBase
    {
        private static ApiTestBase<Program> _apiTestBase = null!;

        protected static IServiceCollection ServiceCollection { get; private set; } = null!;

        /// <summary>
        ///     The host's provider - the very container the static asserts resolve from.
        /// </summary>
        protected static IServiceProvider Services => _apiTestBase.Services;

        /// <summary>Starts the host once; called by <see cref="ApiHostFixture"/>, the xUnit counterpart of MSTest's AssemblyInitialize.</summary>
        internal static void AssemblyInitialize()
        {
            // Use Program or Startup as entry point for proper WebApplicationFactory support
            // - Program: for minimal API / top-level statements (Program.cs)
            // - Startup: for traditional Startup.cs class
            _apiTestBase = new ApiTestBase<Program>("Development",
                                                    (services,
                                                     configuration) =>
                                                    {
                                                        ServiceCollection = services;

                                                        services.AddAssertableHttpClient(configuration,

                                                                                         settings =>
                                                                                         {
                                                                                             settings.DifferenceFunc = TestHelpers.IgnoreIdDifferences;
                                                                                             settings.OutputMode = OutputMode.Human;
                                                                                             settings.OutputRendering = OutputRendering.Graphics;
                                                                                         });
                                                    });

            Client = _apiTestBase.CreateClient();
        }

        protected static HttpClient Client { get; private set; } = null!;

        internal static HttpClient SharedClient => Client;

        /// <summary>
        ///     A further client against the same host - for tests that configure a client (default credentials, …)
        ///     without touching the one every other test shares.
        /// </summary>
        protected static HttpClient CreateClient()
        {
            return _apiTestBase.CreateClient();
        }

        internal static void AssemblyCleanup()
        {
            _apiTestBase.Dispose();
            Client.Dispose();
        }
    }
}