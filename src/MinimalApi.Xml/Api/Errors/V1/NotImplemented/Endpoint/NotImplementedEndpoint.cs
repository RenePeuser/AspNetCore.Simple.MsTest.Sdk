using Extensions.Pack;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.Endpoints;
using MinimalApi.Xml.ErrorHandling.Exceptions;

namespace MinimalApi.Xml.Api.Errors.V1.NotImplemented.Endpoint
{
    // ═══════════════════════════════════════════════════════════════════════════════════
    // 🎯 SERVICE REGISTRATION: NotImplementedEndpoint
    // ═══════════════════════════════════════════════════════════════════════════════════
    public static class AddNotImplementedEndpointExtension
    {
        public static void AddNotImplementedEndpoint(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<IEndpoint, NotImplementedEndpoint>();
        }
    }

    internal sealed class NotImplementedEndpoint : IEndpoint
    {
        public void Map(IEndpointRouteBuilder routeBuilder)
        {
            routeBuilder.MapPost("errors/not-implemented", () =>
                        {
                            throw new ProblemDetailsException("Implementation is missing",
                                                              "Here are error details",
                                                              ("PropertyA", "A"),
                                                              ("PropertyB", "B"));
                        })
                        .WithName("throwNotImplementedV1")
                        .WithSummary("Throws a not implemented exception")
                        .WithTags("Errors")
                        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError)
                        .MapToApiVersion(1);
        }
    }
}