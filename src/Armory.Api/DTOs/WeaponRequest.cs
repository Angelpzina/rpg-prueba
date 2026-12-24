namespace Armory.Api.DTOs;

//same request for POST and PUT.
//receive the IDs, not the full rarity and class objects
public record WeaponRequest(
    string? Name,
    string? Description,
    decimal? Price,
    int? RarityId,
    List<int>? Classes
);