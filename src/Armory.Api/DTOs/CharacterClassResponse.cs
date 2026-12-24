namespace Armory.Api.DTOs;

//return class information without exposing the DB entity
public record CharacterClassResponse(
    int Id,
    string Name,
    string? Description
);