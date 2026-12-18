using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.Api.Persons.V1;

namespace MinimalApi.Xml.Api.Persons
{
    internal static class Startup
    {
        internal static void AddPersons(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddPersonsV1();
        }
    }
}