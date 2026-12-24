using Armory.Api.DTOs;
using Armory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Armory.Api.Controllers;

[ApiController]
[Route("api/v1/classes")]
public class CharacterClassesController : ControllerBase
{
    private readonly CharacterClassService _characterClassService;

    public CharacterClassesController(
        CharacterClassService characterClassService
    )
    {
        _characterClassService = characterClassService;
    }

    //GET all registered classes
    [HttpGet]
    public async Task<ActionResult<List<CharacterClassResponse>>>
        GetClassesAsync()
    {
        var classList = await _characterClassService.GetClassesAsync();

        return Ok(classList);
    }

    //GET a specific class by Id
    [HttpGet("{id:int}", Name = nameof(GetClassByIdAsync))]
    public async Task<ActionResult<CharacterClassResponse>>
        GetClassByIdAsync(int id)
    {
        var characterClass = await _characterClassService
            .GetClassByIdAsync(id);

        return Ok(characterClass);
    }

    [HttpPost]
    public async Task<ActionResult<CharacterClassResponse>>
        CreateClassAsync(CharacterClassRequest request)
    {
        var characterClass = await _characterClassService
            .CreateClassAsync(request);

        //return 201 and the URL of the class we just created
        return CreatedAtRoute(
            nameof(GetClassByIdAsync),
            new { id = characterClass.Id },
            characterClass
        );
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CharacterClassResponse>>
        UpdateClassAsync(int id, CharacterClassRequest request)
    {
        var characterClass = await _characterClassService
            .UpdateClassAsync(id, request);

        return Ok(characterClass);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteClassAsync(int id)
    {
        await _characterClassService.DeleteClassAsync(id);

        //None to return after deleting the class
        return NoContent();
    }
}