
using Armory.Api.DTOs;
using Armory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Armory.Api.Controllers;

[ApiController]
[Route("api/v1/weapons")]
public class WeaponsController : ControllerBase
{
    private readonly WeaponService _weaponService;

    public WeaponsController(WeaponService weaponService)
    {
        _weaponService = weaponService;
    }

    //get active weapons can use filters and pagination
    [HttpGet]
    public async Task<ActionResult<PagedResponse<WeaponResponse>>>
        GetWeaponsAsync([FromQuery] WeaponQuery filters)
    {
        var weaponList = await _weaponService
            .GetWeaponsAsync(filters);

        return Ok(weaponList);
    }

    //get a specific active weapon by ID
    [HttpGet("{id:int}", Name = nameof(GetWeaponByIdAsync))]
    public async Task<ActionResult<WeaponResponse>>
        GetWeaponByIdAsync(int id)
    {
        var weapon = await _weaponService
            .GetWeaponByIdAsync(id);

        return Ok(weapon);
    }

    [HttpPost]
    public async Task<ActionResult<WeaponResponse>>
        CreateWeaponAsync(WeaponRequest request)
    {
        var weapon = await _weaponService
            .CreateWeaponAsync(request);

        //return 201 with the URL of the new weapon
        return CreatedAtRoute(
            nameof(GetWeaponByIdAsync),
            new { id = weapon.Id },
            weapon
        );
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WeaponResponse>>
        UpdateWeaponAsync(int id, WeaponRequest request)
    {
        var weapon = await _weaponService
            .UpdateWeaponAsync(id, request);

        return Ok(weapon);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteWeaponAsync(int id)
    {
        await _weaponService.DeleteWeaponAsync(id);

        //nothing to return after deleting the weapon
        return NoContent();
    }
}
