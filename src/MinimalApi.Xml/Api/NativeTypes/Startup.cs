using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.Api.NativeTypes.V1;

namespace MinimalApi.Xml.Api.NativeTypes
{
    internal static class Startup
    {
        internal static void AddNativeTypes(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddNativeTypesV1();
        }
    }
}