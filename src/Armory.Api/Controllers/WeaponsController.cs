using Armory.Api.DTOs;
using Armory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Armory.Api.Controllers;

[ApiController]
[Route("api/v1/weapons")]
[Produces("application/json")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class WeaponsController : ControllerBase
{
    private readonly WeaponService _weaponService;

    public WeaponsController(WeaponService weaponService)
    {
        _weaponService = weaponService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<WeaponResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PagedResponse<WeaponResponse>>> GetWeaponsAsync(
        [FromQuery] WeaponQuery filters)
    {
        var weapons = await _weaponService.GetWeaponsAsync(filters);

        return Ok(weapons);
    }

    [HttpGet("{id:int}", Name = nameof(GetWeaponByIdAsync))]
    [ProducesResponseType(typeof(WeaponResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WeaponResponse>> GetWeaponByIdAsync(int id)
    {
        var weapon = await _weaponService.GetWeaponByIdAsync(id);

        return Ok(weapon);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WeaponResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<WeaponResponse>> CreateWeaponAsync(
        WeaponRequest request)
    {
        var weapon = await _weaponService.CreateWeaponAsync(request);

        //return the URL of the new weapon in the header
        return CreatedAtRoute(
            nameof(GetWeaponByIdAsync),
            new { id = weapon.Id },
            weapon
        );
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(WeaponResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<WeaponResponse>> UpdateWeaponAsync(
        int id,
        WeaponRequest request)
    {
        var weapon = await _weaponService.UpdateWeaponAsync(id, request);

        return Ok(weapon);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteWeaponAsync(int id)
    {
        // the service handles the soft delete
        await _weaponService.DeleteWeaponAsync(id);

        return NoContent();
    }
}