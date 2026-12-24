namespace Armory.Api.DTOs;

//return the rarity and classes with their names
public record WeaponResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    RaritySummary Rarity,
    List<CharacterClassSummary> Classes
);