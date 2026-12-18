using Extensions.Pack;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.Endpoints;

namespace MinimalApi.Xml.Api.Persons.V1
{
    // ═══════════════════════════════════════════════════════════════════════════════════
    // 🎯 SERVICE REGISTRATION: CreatePersonEndpoint
    // ═══════════════════════════════════════════════════════════════════════════════════
    public static class AddCreatePersonEndpointExtension
    {
        public static void AddCreatePersonEndpoint(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<IEndpoint, CreatePersonEndpoint>();
        }
    }

    internal sealed class CreatePersonEndpoint : IEndpoint
    {
        public void Map(IEndpointRouteBuilder routeBuilder)
        {
            routeBuilder.MapPost("persons", (Person person) =>
                        {
                            if (string.IsNullOrWhiteSpace(person.Name))
                            {
                                return Results.BadRequest(new ErrorMessage(400, "Invalid request"));
                            }

                            return Results.Created($"persons/{person.Id}", person);
                        })
                        .WithName("createPersonV1")
                        .WithSummary("Creates a new person")
                        .WithTags("Persons")
                        .Accepts<Person>("application/xml")
                        .Produces<Person>(StatusCodes.Status201Created)
                        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError)
                        .MapToApiVersion(1);
        }
    }
}