using Armory.Api.DTOs;
using Armory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Armory.Api.Controllers;

[ApiController]
[Route("api/v1/classes")]
[Produces("application/json")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class CharacterClassesController : ControllerBase
{
    private readonly CharacterClassService _characterClassService;

    public CharacterClassesController(
        CharacterClassService characterClassService)
    {
        _characterClassService = characterClassService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<CharacterClassResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CharacterClassResponse>>> GetClassesAsync()
    {
        var characterClasses = await _characterClassService.GetClassesAsync();

        return Ok(characterClasses);
    }

    [HttpGet("{id:int}", Name = nameof(GetClassByIdAsync))]
    [ProducesResponseType(typeof(CharacterClassResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CharacterClassResponse>> GetClassByIdAsync(int id)
    {
        var characterClass = await _characterClassService.GetClassByIdAsync(id);

        return Ok(characterClass);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CharacterClassResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CharacterClassResponse>> CreateClassAsync(
        CharacterClassRequest request)
    {
        var characterClass = await _characterClassService.CreateClassAsync(request);

        //return the URL of the new class in the header
        return CreatedAtRoute(
            nameof(GetClassByIdAsync),
            new { id = characterClass.Id },
            characterClass
        );
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CharacterClassResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CharacterClassResponse>> UpdateClassAsync(
        int id,
        CharacterClassRequest request)
    {
        var characterClass = await _characterClassService.UpdateClassAsync(id, request);

        return Ok(characterClass);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DeleteClassAsync(int id)
    {
        await _characterClassService.DeleteClassAsync(id);

        return NoContent();
    }
}