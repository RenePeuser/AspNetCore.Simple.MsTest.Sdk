using System;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Authentication;
using System.Threading.Tasks;
using Extensions.Pack;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace MinimalApi.Xml.ErrorHandling.Strategies.Specific
{
    public static class AddDefaultExceptionHandlerExtension
    {
        public static void AddDefaultExceptionHandler(this IServiceCollection services)
        {
            services.AddSingletonIfNotExists<ISpecificErrorHandler, DefaultExceptionHandler>();
        }
    }

    internal sealed class DefaultExceptionHandler : SpecificErrorHandler<Exception>
    {
        protected override bool CanHandleException(Exception exception)
        {
            // this is the default, which can handle all, so if no other handled the exception this one will.
            return true;
        }

        protected override Task HandleAsync(HttpContext context,
                                            Exception exception)
        {
            context.Response.ContentType = "application/problem+xml; charset=utf-8";

            // If there is no specific exception error handling then internal server error.
            context.Response.StatusCode = GetErrorCode(exception).Cast<int>();

            var problemDetails = new ProblemDetails
            {
                Title = $"{exception.GetType().Name} was thrown.",
                Detail = exception.Message,
                Status = context.Response.StatusCode
            };

            var problemDetailsSerialized = MinimalApi.Xml.XmlSupport.XmlText.WriteProblem(problemDetails);

            return context.Response.WriteAsync(problemDetailsSerialized);
        }

        private HttpStatusCode GetErrorCode(Exception exception)
        {
            return exception switch
            {
                ValidationException => HttpStatusCode.BadRequest,
                FormatException => HttpStatusCode.BadRequest,
                AuthenticationException => HttpStatusCode.Unauthorized,
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                NotImplementedException => HttpStatusCode.NotImplemented,
                _ => HttpStatusCode.InternalServerError
            };
        }
    }
}