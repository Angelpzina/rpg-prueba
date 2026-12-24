using Armory.Api.DTOs;

namespace Armory.Api.Exceptions;

public class ApiException : Exception
{
    public int StatusCode { get; }

    public IReadOnlyList<ApiError> Errors { get; }

    public ApiException(
        int statusCode,
        IReadOnlyList<ApiError> errors
    ) : base("API request failed.")
    {
        StatusCode = statusCode;
        Errors = errors;
    }
}