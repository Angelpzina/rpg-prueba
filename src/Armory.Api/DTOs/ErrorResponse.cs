namespace Armory.Api.DTOs;

public record ErrorResponse(
    IReadOnlyList<ApiError> Errors
);