using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using NZWalks.API.Middleware;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Extensions
{
    public static class ErrorHandlingExtensions
    {
        public static IServiceCollection AddGlobalErrorHandling(
            this IServiceCollection services)
        {
            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.AddProblemDetails();

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .SelectMany(x => x.Value!.Errors)
                        .Select(x => x.ErrorMessage);

                    var response = new ErrorResponseDto(
                        "BadRequest, Bad Request",
                        StatusCodes.Status400BadRequest,
                        string.Join("; ", errors)
                    );

                    return new BadRequestObjectResult(response);
                };
            });

            return services;
        }

        public static IApplicationBuilder UseGlobalErrorHandling(
            this IApplicationBuilder app)
        {
            app.UseExceptionHandler();

            app.UseStatusCodePages(async statusCodeContext =>
            {
                var context = statusCodeContext.HttpContext;
                var statusCode = context.Response.StatusCode;

                var reason = statusCode switch
                {
                    400 => "BadRequest",
                    401 => "Unauthorized",
                    403 => "Forbidden",
                    404 => "NotFound",
                    405 => "MethodNotAllowed",
                    406 => "NotAcceptable",
                    409 => "Conflict",
                    415 => "UnsupportedMediaType",
                    422 => "UnprocessableEntity",
                    429 => "TooManyRequests",
                    _ => "Error"
                };

                var response = new ErrorResponseDto(
                    $"{reason}, {ReasonPhrases.GetReasonPhrase(statusCode)}",
                    statusCode,
                    ReasonPhrases.GetReasonPhrase(statusCode)
                );

                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(response);
            });

            return app;
        }
    }
}
