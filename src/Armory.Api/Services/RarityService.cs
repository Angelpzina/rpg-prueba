using Armory.Api.Data;
using Armory.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Armory.Api.Services;

public class RarityService
{
    private readonly ArmoryDbContext _dbContext;

    public RarityService(ArmoryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<RarityResponse>> GetRaritiesAsync()
    {
        return await _dbContext.Rarities
            .AsNoTracking()
            .OrderBy(rarity => rarity.Id)
            .Select(rarity => new RarityResponse(
                rarity.Id,
                rarity.Name,
                rarity.MinPrice,
                rarity.MaxPrice,
                rarity.MaxClasses
            ))
            .ToListAsync();
    }
}