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
    // 🎯 SERVICE REGISTRATION: GetAnotherStringEndpoint
    // ═══════════════════════════════════════════════════════════════════════════════════
    public static class AddGetAnotherStringEndpointExtension
    {
        public static void AddGetAnotherStringEndpoint(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<IEndpoint, GetAnotherStringEndpoint>();
        }
    }

    internal sealed class GetAnotherStringEndpoint : IEndpoint
    {
        public void Map(IEndpointRouteBuilder routeBuilder)
        {
            routeBuilder.MapGet("native-types/another-string", () => Results.Ok("Different text"))
                        .WithName("getAnotherStringV1")
                        .WithSummary("Returns a different string")
                        .WithTags("NativeTypes")
                        .Produces<string>(StatusCodes.Status200OK)
                        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError)
                        .MapToApiVersion(1);
        }
    }
}