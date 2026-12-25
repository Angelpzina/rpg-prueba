using Armory.Api.DTOs;
using Armory.Tests.Support;
using Reqnroll;
using Xunit;

namespace Armory.Tests.StepDefinitions;

[Binding]
public class RaritySteps
{
    private readonly TestContext _testContext;

    public RaritySteps(TestContext testContext)
    {
        _testContext = testContext;
    }

    [Then("debería ver las rarezas {string}, {string}, {string} y {string} con su precio mínimo, precio máximo y máximo de clases")]
    public async Task CheckRarityCatalogAsync(
        string common,
        string rare,
        string epic,
        string legendary)
    {
        var rarityList = await _testContext
            .ReadResponseAsync<List<RarityResponse>>();

        Assert.Equal(4, rarityList.Count);

        //check the initial values from the requirements
        Assert.Contains(
            new RarityResponse(1, common, 1.00m, 100.00m, null),
            rarityList);

        Assert.Contains(
            new RarityResponse(2, rare, 100.01m, 500.00m, null),
            rarityList);

        Assert.Contains(
            new RarityResponse(3, epic, 500.01m, 2000.00m, null),
            rarityList);

        Assert.Contains(
            new RarityResponse(4, legendary, 2000.01m, 10000.00m, 1),
            rarityList);
    }

    [Then("la rareza {string} debería tener máximo {int} clase")]
    public async Task CheckMaxClassesAsync(
        string rarityName,
        int maxClasses)
    {
        var rarityList = await _testContext
            .ReadResponseAsync<List<RarityResponse>>();

        var rarity = Assert.Single(
            rarityList,
            rarity => rarity.Name == rarityName);

        Assert.Equal(maxClasses, rarity.MaxClasses);
    }
}