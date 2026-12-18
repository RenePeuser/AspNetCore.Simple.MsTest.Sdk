using AspNetCore.Simple.Sdk.ErrorHandling;
using AspNetCore.Simple.Sdk.Startups;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Controllers.Xml
{
    /// <summary>
    /// The Controllers sample with XML as the only transport format. The json formatters are removed, so
    /// a request with a json body fails with 415 and every response is XML - nothing can pass by accident.
    /// </summary>
    public class Startup(IConfiguration configuration,
                         IWebHostEnvironment webHostEnvironment) : SimpleStartup(configuration, webHostEnvironment, new PathString("/api"))
    {
        public override void ConfigureServices(IServiceCollection services)
        {
            base.ConfigureServices(services);

            services.AddMvc(config =>
                    {
                        config.Filters.Clear();

                        // The error middleware of AspNetCore.Simple.Sdk always writes json. Catching the
                        // ProblemDetailsException in mvc hands the problem details to the output formatter
                        // instead, which writes application/problem+xml.
                        config.Filters.Add<ProblemDetailsAsXmlFilter>();

                        config.InputFormatters.RemoveType<SystemTextJsonInputFormatter>();
                        config.OutputFormatters.RemoveType<SystemTextJsonOutputFormatter>();
                        config.OutputFormatters.RemoveType<StringOutputFormatter>();
                    })
                    .AddXmlSerializerFormatters();

            services.Configure<ApiVersioningOptions>(options => options.ApiVersionReader = ApiVersionReader.Combine(new UrlSegmentApiVersionReader(),
                                                                                                                     new QueryStringApiVersionReader("api-version", "ver"),
                                                                                                                     new HeaderApiVersionReader("x-api-version", "x-custom-version"),
                                                                                                                     new MediaTypeApiVersionReader("v")));
        }
    }

    internal sealed class ProblemDetailsAsXmlFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not ProblemDetailsException problemDetailsException)
            {
                return;
            }

            var problemDetails = problemDetailsException.ProblemDetails;

            context.Result = new ObjectResult(problemDetails)
            {
                StatusCode = problemDetails.Status,
                ContentTypes = { "application/problem+xml" }
            };

            context.ExceptionHandled = true;
        }
    }
}