namespace Armory.Api.DTOs;

//same request for creating and updating a class
public record CharacterClassRequest(
    string? Name,
    string? Description
);