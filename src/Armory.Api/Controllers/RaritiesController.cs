using Armory.Api.DTOs;
using Armory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Armory.Api.Controllers;

[ApiController]
[Route("api/v1/rarities")]
public class RaritiesController : ControllerBase
{
    private readonly RarityService _rarityService;

    public RaritiesController(RarityService rarityService)
    {
        _rarityService = rarityService;
    }

    [HttpGet]
    public async Task<ActionResult<List<RarityResponse>>> GetRaritiesAsync()
    {
        var rarityList = await _rarityService.GetRaritiesAsync();

        return Ok(rarityList);
    }
}