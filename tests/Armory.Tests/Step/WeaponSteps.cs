using Armory.Api.Data;
using Armory.Api.DTOs;
using Armory.Api.Models;
using Armory.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Globalization;
using Reqnroll;
using Xunit;

namespace Armory.Tests.StepDefinitions;

[Binding]
public class WeaponSteps
{
    private readonly TestContext _testContext;

    public WeaponSteps(TestContext testContext)
    {
        _testContext = testContext;
    }

    //prepare the weapons for each scenario

    [Given("existe el arma {string} que solo puede usar la clase {string}")]
    [Given("existe el arma {string} que solo puede usar {string}")]
    public async Task CreateWeaponWithOneClassAsync(
        string weaponName,
        string className)
    {
        await CreateWeaponAsync(
            weaponName, "Común", className);
    }

    [Given("existe el arma {string} que pueden usar las clases {string} y {string}")]
    [Given("existe el arma {string} que pueden usar {string} y {string}")]
    public async Task CreateWeaponWithTwoClassesAsync(
        string weaponName,
        string firstClass,
        string secondClass)
    {
        await CreateWeaponAsync(
            weaponName, "Común", firstClass, secondClass);
    }

    [Given("existe el arma {string} {word} que solo puede usar {string}")]
    public async Task CreateWeaponWithRarityAsync(
        string weaponName,
        string rarityName,
        string className)
    {
        await CreateWeaponAsync(
            weaponName, rarityName, className);
    }

    [Given("existe el arma {string} {word} que pueden usar {string} y {string}")]
    public async Task CreateWeaponWithRarityAndClassesAsync(
        string weaponName,
        string rarityName,
        string firstClass,
        string secondClass)
    {
        await CreateWeaponAsync(
            weaponName, rarityName, firstClass, secondClass);
    }

    [Given("existe el arma {string} que pueden usar {string}, {string} y {string}")]
    public async Task CreateWeaponWithThreeClassesAsync(
        string weaponName,
        string firstClass,
        string secondClass,
        string thirdClass)
    {
        await CreateWeaponAsync(
            weaponName, "Común",
            firstClass, secondClass, thirdClass);
    }

    [Given("existen las armas {string} Común, {string} Épica y {string} Raro")]
    public async Task CreateWeaponsWithDifferentRaritiesAsync(
        string firstWeapon,
        string secondWeapon,
        string thirdWeapon)
    {
        await CreateWeaponAsync(
            firstWeapon, "Común", "Guerrero");

        await CreateWeaponAsync(
            secondWeapon, "Épica", "Guerrero");

        await CreateWeaponAsync(
            thirdWeapon, "Rara", "Guerrero");
    }

    [Given("existen {int} armas")]
    public async Task CreateMultipleWeaponsAsync(int weaponCount)
    {
        for (var index = 1; index <= weaponCount; index++)
        {
            await CreateWeaponAsync(
                $"Espada {index}", "Común", "Guerrero");
        }
    }

    [Given("edito el arma {string} para que solo la use {string}")]
    public async Task UpdateWeaponClassAsync(
        string weaponName,
        string className)
    {
        var weapon = await FindWeaponAsync(weaponName);
        var classIds = await GetClassIdsAsync(className);

        var request = new WeaponRequest(
            weapon.Name,
            weapon.Description,
            weapon.Price,
            weapon.RarityId,
            classIds);

        //remove the other classes through the actual API
        using var response = await _testContext.Client
            .PutAsJsonAsync(
                $"/api/v1/weapons/{weapon.Id}",
                request);

        Assert.Equal(200, (int)response.StatusCode);
    }

    //prepare the POST requests

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" (\S+) con precio ([\d.]+) para ""([^""]+)""$")]
    public async Task PrepareWeaponWithOneClassAsync(
        string weaponName,
        string rarityName,
        string price,
        string className)
    {
        var classIds = await GetClassIdsAsync(className);

        await PrepareWeaponRequestAsync(
            weaponName, rarityName, price, classIds);
    }

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" (\S+) con precio ([\d.]+) para ""([^""]+)"" y ""([^""]+)""$")]
    public async Task PrepareWeaponWithTwoClassesAsync(
        string weaponName,
        string rarityName,
        string price,
        string firstClass,
        string secondClass)
    {
        var classIds = await GetClassIdsAsync(
            firstClass, secondClass);

        await PrepareWeaponRequestAsync(
            weaponName, rarityName, price, classIds);
    }

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" (\S+) con precio ([\d.]+) para todas esas clases$")]
    public async Task PrepareWeaponWithAllClassesAsync(
        string weaponName,
        string rarityName,
        string price)
    {
        var classIds = await GetClassIdsAsync();

        await PrepareWeaponRequestAsync(
            weaponName, rarityName, price, classIds);
    }

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" (\S+) con precio ([\d.]+) sin clases$")]
    public async Task PrepareWeaponWithoutClassesAsync(
        string weaponName,
        string rarityName,
        string price)
    {
        await PrepareWeaponRequestAsync(
            weaponName,
            rarityName,
            price,
            new List<int>());
    }

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" (\S+) con precio ([\d.]+) para la clase (\d+)$")]
    public async Task PrepareWeaponWithInvalidClassAsync(
        string weaponName,
        string rarityName,
        string price,
        int classId)
    {
        await PrepareWeaponRequestAsync(
            weaponName,
            rarityName,
            price,
            new List<int> { classId });
    }

    [Given("tengo datos para crear el arma {string} con la rareza {int} para {string}")]
    public async Task PrepareWeaponWithInvalidRarityAsync(
        string weaponName,
        int rarityId,
        string className)
    {
        var classIds = await GetClassIdsAsync(className);

        _testContext.RequestBody = new WeaponRequest(
            weaponName,
            null,
            10.00m,
            rarityId,
            classIds);
    }

    //prepare the PUT requests

    [Given(@"^tengo datos para editarla como (\S+) con precio ([\d.]+) solo para ""([^""]+)""$")]
    public async Task PrepareWeaponUpdateAsync(
        string rarityName,
        string price,
        string className)
    {
        var weapon = await GetCurrentWeaponAsync();

        var rarityId = await GetRarityIdAsync(rarityName);
        var classIds = await GetClassIdsAsync(className);

        _testContext.RequestBody = new WeaponRequest(
            weapon.Name,
            weapon.Description,
            decimal.Parse(price, CultureInfo.InvariantCulture),
            rarityId,
            classIds);
    }

    [Given(@"^tengo datos para editarla como (\S+) con precio ([\d.]+) sin cambiar sus clases$")]
    public async Task PrepareWeaponUpdateWithSameClassesAsync(
        string rarityName,
        string price)
    {
        var weapon = await GetCurrentWeaponAsync();
        var rarityId = await GetRarityIdAsync(rarityName);

        //keep the current classes to test the new rarity limit
        var classIds = weapon.WeaponClasses
            .Select(weaponClass => weaponClass.ClassId)
            .ToList();

        _testContext.RequestBody = new WeaponRequest(
            weapon.Name,
            weapon.Description,
            decimal.Parse(price, CultureInfo.InvariantCulture),
            rarityId,
            classIds);
    }

    //HTTP requests

    [When(@"^hago un (GET|PUT|DELETE) a /api/v1/weapons/\{id\} de ""([^""]+)""$")]
    public async Task SendWeaponRequestAsync(
        string httpMethod,
        string weaponName)
    {
        var weapon = await FindWeaponAsync(weaponName);

        //get the actual weapon ID from the db
        _testContext.ResourceId = weapon.Id;

        var route = $"/api/v1/weapons/{weapon.Id}";

        _testContext.Response?.Dispose();

        _testContext.Response = httpMethod switch
        {
            "GET" => await _testContext.Client
                .GetAsync(route),

            "PUT" => await _testContext.Client
                .PutAsJsonAsync(
                    route, _testContext.RequestBody),

            "DELETE" => await _testContext.Client
                .DeleteAsync(route),

            _ => throw new InvalidOperationException(
                "Unsupported HTTP method.")
        };
    }

    [When(@"^hago un GET a /api/v1/weapons filtrando por la clase ""([^""]+)""$")]
    public async Task FilterWeaponsByClassAsync(
        string className)
    {
        var classIds = await GetClassIdsAsync(className);

        await GetWeaponListAsync(
            $"classId={classIds.Single()}");
    }

    [When(@"^hago un GET a /api/v1/weapons con name ""([^""]+)"" y la rareza ""([^""]+)""$")]
    public async Task FilterWeaponsByNameAndRarityAsync(
        string weaponName,
        string rarityName)
    {
        var rarityId = await GetRarityIdAsync(rarityName);

        //encode the name before adding to the URL
        var encodedName = Uri.EscapeDataString(weaponName);

        await GetWeaponListAsync(
            $"name={encodedName}&rarityId={rarityId}");
    }

    [When(@"^hago un GET a /api/v1/weapons con page (\d+) y pageSize (\d+)$")]
    public async Task GetPaginatedWeaponsAsync(
        int page,
        int pageSize)
    {
        await GetWeaponListAsync(
            $"page={page}&pageSize={pageSize}");
    }

    //check the API responses

    [Then("el arma {string} debería mostrar la rareza {string} y las clases {string} y {string} con su nombre")]
    public async Task CheckWeaponListDetailsAsync(
        string weaponName,
        string rarityName,
        string firstClass,
        string secondClass)
    {
        var response = await ReadWeaponListAsync();

        var weapon = Assert.Single(
            response.Items,
            weapon => weapon.Name == weaponName);

        Assert.Equal(rarityName, weapon.Rarity.Name);

        //compare the classes
        Assert.Equal(
            new[] { firstClass, secondClass }
                .OrderBy(name => name),

            weapon.Classes
                .Select(characterClass => characterClass.Name)
                .OrderBy(name => name));
    }

    [Then("debería ver solo {string}")]
    public async Task CheckSingleWeaponAsync(
        string weaponName)
    {
        var response = await ReadWeaponListAsync();

        var weapon = Assert.Single(response.Items);

        Assert.Equal(weaponName, weapon.Name);
    }

    [Then("debería ver solo {string} y {string}")]
    public async Task CheckTwoWeaponsAsync(
        string firstWeapon,
        string secondWeapon)
    {
        var response = await ReadWeaponListAsync();

        Assert.Equal(
            new[] { firstWeapon, secondWeapon }
                .OrderBy(name => name),

            response.Items
                .Select(weapon => weapon.Name)
                .OrderBy(name => name));
    }

    [Then("debería recibir {int} armas")]
    public async Task CheckWeaponCountAsync(
        int expectedCount)
    {
        var response = await ReadWeaponListAsync();

        Assert.Equal(expectedCount, response.Items.Count);
    }

    [Then("totalCount debería ser {int}")]
    public async Task CheckTotalCountAsync(
        int expectedTotal)
    {
        var response = await ReadWeaponListAsync();

        Assert.Equal(expectedTotal, response.TotalCount);
    }

    [Then("debería ver su precio, la rareza {string} y la clase {string} con sus nombres")]
    public async Task CheckWeaponDetailsAsync(
        string rarityName,
        string className)
    {
        var response = await _testContext
            .ReadResponseAsync<WeaponResponse>();

        var weapon = await GetCurrentWeaponAsync();

        Assert.Equal(weapon.Id, response.Id);
        Assert.Equal(weapon.Name, response.Name);
        Assert.Equal(weapon.Description, response.Description);
        Assert.Equal(weapon.Price, response.Price);
        Assert.Equal(weapon.RarityId, response.Rarity.Id);
        Assert.Equal(rarityName, response.Rarity.Name);

        var characterClass = Assert.Single(response.Classes);

        Assert.Equal(className, characterClass.Name);
        Assert.Equal(
            weapon.WeaponClasses.Single().ClassId,
            characterClass.Id);
    }

    // check the actual records in the database

    [Then("el arma {string} debería existir en la base de datos ligada a las {int} clases")]
    public async Task CheckWeaponClassesAsync(
        string weaponName,
        int expectedClassCount)
    {
        var weapon = await FindWeaponAsync(weaponName);

        Assert.True(weapon.IsActive);

        Assert.Equal(
            expectedClassCount,
            weapon.WeaponClasses.Count);

        var classIds = await GetClassIdsAsync();

        Assert.Equal(
            classIds.OrderBy(id => id),

            weapon.WeaponClasses
                .Select(weaponClass => weaponClass.ClassId)
                .OrderBy(id => id));
    }

    [Then(@"^en la base de datos ""([^""]+)"" debería ser (\S+), costar ([\d.]+) y solo usarla ""([^""]+)""$")]
    public async Task CheckUpdatedWeaponAsync(
        string weaponName,
        string rarityName,
        string price,
        string className)
    {
        var weapon = await FindWeaponAsync(weaponName);

        Assert.Equal(_testContext.ResourceId, weapon.Id);
        Assert.Equal(rarityName, weapon.Rarity.Name);

        Assert.Equal(
            decimal.Parse(price, CultureInfo.InvariantCulture),
            weapon.Price);

        var weaponClass = Assert.Single(
            weapon.WeaponClasses);

        Assert.Equal(
            className,
            weaponClass.CharacterClass.Name);
    }

    [Then("en la base de datos {string} debería seguir siendo {word}")]
    public async Task CheckWeaponRarityUnchangedAsync(
        string weaponName,
        string rarityName)
    {
        var weapon = await FindWeaponAsync(weaponName);

        Assert.Equal(_testContext.ResourceId, weapon.Id);
        Assert.Equal(rarityName, weapon.Rarity.Name);
    }

    [Then("el arma {string} debería estar inactiva en la base de datos")]
    public async Task CheckWeaponDeletedAsync(
        string weaponName)
    {
        var weapon = await FindWeaponAsync(weaponName);

        //soft delete, the record must still exist
        Assert.False(weapon.IsActive);

        //the API should no longer return this weapon
        using var response = await _testContext.Client
            .GetAsync($"/api/v1/weapons/{weapon.Id}");

        Assert.Equal(404, (int)response.StatusCode);
    }

    //helper methods

    private async Task CreateWeaponAsync(
        string weaponName,
        string rarityName,
        params string[] classNames)
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        var catalogName = NormalizeRarityName(rarityName);

        var rarity = await dbContext.Rarities
            .SingleAsync(rarity => rarity.Name == catalogName);

        var weapon = new Weapon
        {
            Name = weaponName,
            Description = $"Descripción de {weaponName}",
            RarityId = rarity.Id,

            //use a valid price from rarity catalog
            Price = rarity.MinPrice,
            IsActive = true
        };

        foreach (var className in classNames)
        {
            var characterClass = await dbContext.CharacterClasses
                .SingleOrDefaultAsync(characterClass =>
                    characterClass.Name == className);

            //reuse the class if already exists
            if (characterClass is null)
            {
                characterClass = new CharacterClass
                {
                    Name = className,
                    Description = $"Descripción de {className}"
                };

                dbContext.CharacterClasses.Add(characterClass);
            }

            weapon.WeaponClasses.Add(new WeaponClass
            {
                CharacterClass = characterClass
            });
        }

        dbContext.Weapons.Add(weapon);

        await dbContext.SaveChangesAsync();

        //save  ID for next steps
        _testContext.ResourceId = weapon.Id;
    }

    private async Task<int> GetRarityIdAsync(
        string rarityName)
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        var catalogName = NormalizeRarityName(rarityName);

        return await dbContext.Rarities
            .Where(rarity => rarity.Name == catalogName)
            .Select(rarity => rarity.Id)
            .SingleAsync();
    }

    private static string NormalizeRarityName(
        string rarityName)
    {
        //the document uses Raro and Rara
        return rarityName == "Raro" ? "Rara" : rarityName;
    }

    private async Task<List<int>> GetClassIdsAsync(
        params string[] classNames)
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        var classQuery = dbContext.CharacterClasses
            .AsNoTracking();

        //no names means all classes in the scenario
        if (classNames.Length > 0)
        {
            classQuery = classQuery.Where(characterClass =>
                classNames.Contains(characterClass.Name));
        }

        var classIds = await classQuery
            .OrderBy(characterClass => characterClass.Id)
            .Select(characterClass => characterClass.Id)
            .ToListAsync();

        if (classNames.Length > 0)
        {
            Assert.Equal(classNames.Length, classIds.Count);
        }

        return classIds;
    }

    private async Task<Weapon> FindWeaponAsync(
        string weaponName)
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        return await dbContext.Weapons
            .AsNoTracking()
            .Include(weapon => weapon.Rarity)
            .Include(weapon => weapon.WeaponClasses)
                .ThenInclude(weaponClass =>
                    weaponClass.CharacterClass)
            .SingleAsync(weapon =>
                weapon.Name == weaponName);
    }

    private async Task<Weapon> GetCurrentWeaponAsync()
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        return await dbContext.Weapons
            .AsNoTracking()
            .Include(weapon => weapon.WeaponClasses)
            .SingleAsync(weapon =>
                weapon.Id == _testContext.ResourceId);
    }

    private async Task PrepareWeaponRequestAsync(
        string weaponName,
        string rarityName,
        string price,
        List<int> classIds)
    {
        var rarityId = await GetRarityIdAsync(rarityName);

        //use decimal format
        var weaponPrice = decimal.Parse(
            price, CultureInfo.InvariantCulture);

        _testContext.RequestBody = new WeaponRequest(
            weaponName,
            $"Descripción de {weaponName}",
            weaponPrice,
            rarityId,
            classIds);
    }

    private async Task GetWeaponListAsync(
        string queryString)
    {
        _testContext.Response?.Dispose();

        _testContext.Response = await _testContext.Client
            .GetAsync($"/api/v1/weapons?{queryString}");
    }

    private async Task<PagedResponse<WeaponResponse>>
        ReadWeaponListAsync()
    {
        return await _testContext
            .ReadResponseAsync<PagedResponse<WeaponResponse>>();
    }
}