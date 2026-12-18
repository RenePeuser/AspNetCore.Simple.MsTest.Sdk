using System.Collections.Immutable;
using System.Threading.Tasks;
using Extensions.Pack;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.ErrorHandling.Exceptions;

namespace MinimalApi.Xml.ErrorHandling.Strategies.Specific
{
    public static class AddSecurityProblemExceptionHandlerExtension
    {
        public static void AddSecurityProblemExceptionHandler(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<ISpecificErrorHandler, SecurityProblemExceptionHandler>();
        }
    }

    internal sealed class SecurityProblemExceptionHandler : SpecificErrorHandler<SecurityProblemException>
    {
        protected override async Task HandleAsync(HttpContext context,
                                                  SecurityProblemException exception)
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