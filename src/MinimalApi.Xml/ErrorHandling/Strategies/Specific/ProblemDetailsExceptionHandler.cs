using System.Collections.Immutable;
using System.Threading.Tasks;
using Extensions.Pack;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.ErrorHandling.Exceptions;

namespace MinimalApi.Xml.ErrorHandling.Strategies.Specific
{
    internal static class AddProblemDetailsExceptionHandlerExtension
    {
        public static void AddProblemDetailsExceptionHandler(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<ISpecificErrorHandler, ProblemDetailsExceptionHandler>();
        }
    }

    internal sealed class ProblemDetailsExceptionHandler : SpecificErrorHandler<ProblemDetailsException>
    {
        protected override async Task HandleAsync(HttpContext context,
                                                  ProblemDetailsException exception)
        {
            var headers = context.Response.Headers.ToImmutableList();
            context.Response.Clear();
            context.Response.Headers.AddRange(headers);
            context.Response.ContentType = "application/problem+xml; charset=utf-8";
            context.Response.StatusCode = exception.ProblemDetails.Status ?? StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsync(MinimalApi.Xml.XmlSupport.XmlText.WriteProblem(exception.ProblemDetails)).ConfigureAwait(false);
        }
    }
}