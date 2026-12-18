using System.Collections.Immutable;
using System.Threading.Tasks;
using Extensions.Pack;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Xml.ErrorHandling.Exceptions;

namespace MinimalApi.Xml.ErrorHandling.Strategies.Specific
{
    internal static class AddValidationProblemDetailsExceptionHandlerExtension
    {
        public static void AddValidationProblemDetailsExceptionHandler(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<ISpecificErrorHandler, ValidationProblemDetailsExceptionHandler>();
        }
    }

    internal sealed class ValidationProblemDetailsExceptionHandler : SpecificErrorHandler<ValidationProblemDetailsException>
    {
        protected override async Task HandleAsync(HttpContext context,
                                                  ValidationProblemDetailsException exception)
        {
            var headers = context.Response.Headers.ToImmutableList();
            context.Response.Clear();
            context.Response.Headers.AddRange(headers);
            context.Response.ContentType = "application/problem+xml; charset=utf-8";
            context.Response.StatusCode = exception.ValidationProblemDetails.Status ?? StatusCodes.Status400BadRequest;

            await context.Response.WriteAsync(MinimalApi.Xml.XmlSupport.XmlText.WriteProblem(exception.ValidationProblemDetails)).ConfigureAwait(false);
        }
    }
}