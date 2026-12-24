using Armory.Api.DTOs;
using Armory.Api.Exceptions;
using Armory.Api.Resources;

namespace Armory.Api.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger
    )
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (ApiException apiException)
        {
            if (httpContext.Response.HasStarted)
            {
                throw;
            }

            await WriteErrorResponseAsync(
                httpContext,
                apiException.StatusCode,
                apiException.Errors
            );
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unexpected API error.");

            if (httpContext.Response.HasStarted)
            {
                throw;
            }

            await WriteErrorResponseAsync(
                httpContext,
                StatusCodes.Status500InternalServerError,
                new List<ApiError>
                {
                    new ApiError(
                        null,
                        ErrorMessages.Get("InternalServerError")
                    )
                }
            );
        }
    }

    private static async Task WriteErrorResponseAsync(
        HttpContext httpContext,
        int statusCode,
        IReadOnlyList<ApiError> errors
    )
    {
        httpContext.Response.Clear();
        httpContext.Response.StatusCode = statusCode;

        var errorResponse = new ErrorResponse(errors);

        await httpContext.Response.WriteAsJsonAsync(errorResponse);
    }
}