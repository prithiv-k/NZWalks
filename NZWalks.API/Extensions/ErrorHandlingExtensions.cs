using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using NZWalks.API.Middleware;
using NZWalks.API.Models.DTO;
using System.Text.Json;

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
                    var httpContext = context.HttpContext;
                    var logger = httpContext.RequestServices
                        .GetRequiredService<ILoggerFactory>()
                        .CreateLogger("NZWalks.ModelValidation");

                    var errors = context.ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .SelectMany(x => x.Value!.Errors)
                        .Select(x => x.ErrorMessage)
                        .Where(msg => !string.IsNullOrWhiteSpace(msg))
                        .ToList();

                    var description = errors.Count > 0
                        ? string.Join("; ", errors)
                        : "One or more validation errors occurred.";

                    logger.LogWarning(
                        "400 Validation failed on {Method} {Path}: {Errors}",
                        httpContext.Request.Method,
                        httpContext.Request.Path,
                        description);

                    var response = new ErrorResponseDto(
                        "BadRequest, Bad Request",
                        StatusCodes.Status400BadRequest,
                        description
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

            app.Use(async (context, next) =>
            {
                var originalBody = context.Response.Body;
                await using var buffer = new MemoryStream();
                context.Response.Body = buffer;

                try
                {
                    await next();

                    if (context.Response.StatusCode == StatusCodes.Status415UnsupportedMediaType)
                    {
                        var logger = context.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("NZWalks.UnsupportedMediaType");

                        var (reason, phrase) = GetReasonAndPhrase(
                            StatusCodes.Status415UnsupportedMediaType);

                        logger.LogWarning(
                            "415 {Reason} on {Method} {Path} (Content-Type: {ContentType})",
                            phrase,
                            context.Request.Method,
                            context.Request.Path,
                            context.Request.ContentType ?? "<none>");

                        var response = new ErrorResponseDto(
                            $"{reason}, {phrase}",
                            StatusCodes.Status415UnsupportedMediaType,
                            phrase
                        );

                        buffer.SetLength(0);
                        context.Response.ContentType = "application/json";
                        context.Response.Headers.ContentLength = null;

                        await JsonSerializer.SerializeAsync(
                            buffer,
                            response,
                            cancellationToken: context.RequestAborted);
                    }

                    buffer.Position = 0;
                    await buffer.CopyToAsync(originalBody, context.RequestAborted);
                }
                finally
                {
                    context.Response.Body = originalBody;
                }
            });

            app.UseStatusCodePages(async statusCodeContext =>
            {
                var httpContext = statusCodeContext.HttpContext;
                var statusCode = httpContext.Response.StatusCode;

                var logger = httpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("NZWalks.StatusCodePages");

                var (reason, phrase) = GetReasonAndPhrase(statusCode);

                if (statusCode >= 500)
                {
                    logger.LogError(
                        "{StatusCode} {Reason} on {Method} {Path}",
                        statusCode,
                        phrase,
                        httpContext.Request.Method,
                        httpContext.Request.Path);
                }
                else
                {
                    logger.LogWarning(
                        "{StatusCode} {Reason} on {Method} {Path}",
                        statusCode,
                        phrase,
                        httpContext.Request.Method,
                        httpContext.Request.Path);
                }

                if (httpContext.Response.HasStarted)
                {
                    return;
                }

                var response = new ErrorResponseDto(
                    $"{reason}, {phrase}",
                    statusCode,
                    phrase
                );

                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsJsonAsync(response);
            });

            return app;
        }

        internal static (string Reason, string Phrase) GetReasonAndPhrase(int statusCode)
        {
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
                _ => statusCode >= 500 ? "InternalServerError" : "Error"
            };

            var phrase = ReasonPhrases.GetReasonPhrase(statusCode);
            if (string.IsNullOrWhiteSpace(phrase))
            {
                phrase = reason;
            }

            return (reason, phrase);
        }
    }
}
