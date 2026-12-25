using Armory.Api.DTOs;
using Armory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Armory.Api.Controllers;

[ApiController]
[Route("api/v1/rarities")]
[Produces("application/json")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class RaritiesController : ControllerBase
{
    private readonly RarityService _rarityService;

    public RaritiesController(RarityService rarityService)
    {
        _rarityService = rarityService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<RarityResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RarityResponse>>> GetRaritiesAsync()
    {
        var rarities = await _rarityService.GetRaritiesAsync();

        return Ok(rarities);
    }
}