using Extensions.Pack;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.Endpoints;

namespace MinimalApi.Xml.Api.NativeTypes.V1
{
    // ═══════════════════════════════════════════════════════════════════════════════════
    // 🎯 SERVICE REGISTRATION: GetStringEndpoint
    // ═══════════════════════════════════════════════════════════════════════════════════
    public static class AddGetStringEndpointExtension
    {
        public static void AddGetStringEndpoint(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<IEndpoint, GetStringEndpoint>();
        }
    }

    internal sealed class GetStringEndpoint : IEndpoint
    {
        public void Map(IEndpointRouteBuilder routeBuilder)
        {
            routeBuilder.MapGet("native-types/string", () => Results.Ok("String only"))
                        .WithName("getStringV1")
                        .WithSummary("Returns a simple string")
                        .WithTags("NativeTypes")
                        .Produces<string>(StatusCodes.Status200OK)
                        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError)
                        .MapToApiVersion(1);
        }
    }
}