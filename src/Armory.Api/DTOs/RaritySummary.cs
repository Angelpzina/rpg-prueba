namespace Armory.Api.DTOs;

//only the rarity information needed in the weapon response
public record RaritySummary(
    int Id,
    string Name
);