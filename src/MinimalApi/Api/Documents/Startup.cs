using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Api.Documents.V1;

namespace MinimalApi.Api.Documents
{
    internal static class Startup
    {
        internal static void AddDocuments(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddUploadDocumentEndpoints();
        }
    }
}