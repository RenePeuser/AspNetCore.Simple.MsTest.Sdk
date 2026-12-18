using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.Api.Errors.V1;

namespace MinimalApi.Xml.Api.Errors
{
    internal static class Startup
    {
        internal static void AddErrors(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddErrorsV1();
        }
    }
}