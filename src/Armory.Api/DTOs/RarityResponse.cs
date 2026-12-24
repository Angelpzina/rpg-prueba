namespace Armory.Api.DTOs;

public record RarityResponse(
    int Id,
    string Name,
    decimal MinPrice,
    decimal MaxPrice,
    int? MaxClasses
);