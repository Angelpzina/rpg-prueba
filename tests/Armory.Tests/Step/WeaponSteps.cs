using Armory.Api.Data;
using Armory.Api.DTOs;
using Armory.Api.Models;
using Armory.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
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

    [Given("existe el arma {string} que solo puede usar la clase {string}")]
    [Given("existe el arma {string} que solo puede usar {string}")]
    public async Task CreateWeaponWithOneClassAsync(
        string weaponName,
        string className)
    {
        await CreateWeaponAsync(
            weaponName,
            "Común",
            className);
    }

    [Given("existe el arma {string} que pueden usar las clases {string} y {string}")]
    [Given("existe el arma {string} que pueden usar {string} y {string}")]
    public async Task CreateWeaponWithTwoClassesAsync(
        string weaponName,
        string firstClass,
        string secondClass)
    {
        await CreateWeaponAsync(
            weaponName,
            "Común",
            firstClass,
            secondClass);
    }

    [Given("edito el arma {string} para que solo la use {string}")]
    public async Task UpdateWeaponClassAsync(
        string weaponName,
        string className)
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        var weapon = await dbContext.Weapons
            .AsNoTracking()
            .SingleAsync(weapon => weapon.Name == weaponName);

        var characterClass = await dbContext.CharacterClasses
            .AsNoTracking()
            .SingleAsync(characterClass =>
                characterClass.Name == className);

        var request = new WeaponRequest(
            weapon.Name,
            weapon.Description,
            weapon.Price,
            weapon.RarityId,
            new List<int> { characterClass.Id });

        // remove the other classes through the actual API
        using var response = await _testContext.Client
            .PutAsJsonAsync(
                $"/api/v1/weapons/{weapon.Id}",
                request);

        Assert.Equal(200, (int)response.StatusCode);
    }

    private async Task CreateWeaponAsync(
        string weaponName,
        string rarityName,
        params string[] classNames)
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        var rarity = await dbContext.Rarities
            .SingleAsync(rarity => rarity.Name == rarityName);

        var weapon = new Weapon
        {
            Name = weaponName,
            Description = $"Descripción de {weaponName}",
            RarityId = rarity.Id,
            Price = rarity.MinPrice,
            IsActive = true
        };

        foreach (var className in classNames)
        {
            var characterClass = await dbContext.CharacterClasses
                .SingleOrDefaultAsync(characterClass =>
                    characterClass.Name == className);

            //reuse the class 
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
    }
}