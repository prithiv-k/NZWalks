
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.WebUtilities;
using NZWalks.API.Exceptions;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            this.logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (httpContext.Response.HasStarted)
                return false;

            var statusCode = exception switch
            {
                BadRequestException => StatusCodes.Status400BadRequest,
                NotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };

            var reason = exception switch
            {
                BadRequestException => "BadRequest",
                NotFoundException => "NotFound",
                _ => "InternalServerError"
            };

            if (statusCode == 500)
                logger.LogError(exception, "Unexpected error occurred");
            else
                logger.LogWarning(exception, "API error occurred");

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            var response = new ErrorResponseDto(
                $"{reason}, {ReasonPhrases.GetReasonPhrase(statusCode)}",
                statusCode,
                statusCode == 500
                    ? "An unexpected error occurred."
                    : exception.Message
            );

            await httpContext.Response.WriteAsJsonAsync(
                response,
                cancellationToken
            );

            return true;
        }
    }
}
