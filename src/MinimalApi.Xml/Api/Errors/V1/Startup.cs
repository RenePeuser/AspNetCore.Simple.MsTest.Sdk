using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.Api.Errors.V1.NotImplemented.Endpoint;
using MinimalApi.Xml.Api.Errors.V1.QueryNotImplemented.Endpoint;
using MinimalApi.Xml.Api.Errors.V1.VerbNotImplemented.Endpoint;

namespace MinimalApi.Xml.Api.Errors.V1
{
    internal static class Startup
    {
        internal static void AddErrorsV1(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddNotImplementedEndpoint();
            serviceCollection.AddQueryNotImplementedEndpoint();
            serviceCollection.AddVerbNotImplementedEndpoint();
        }
    }
}