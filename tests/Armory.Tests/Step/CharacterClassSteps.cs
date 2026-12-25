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
public class CharacterClassSteps
{
    private readonly TestContext _testContext;

    public CharacterClassSteps(TestContext testContext)
    {
        _testContext = testContext;
    }

    [Given("existe la clase {string}")]
    [Given("existe la clase {string} sin armas")]
    public async Task CreateClassAsync(string className)
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        var characterClass = new CharacterClass
        {
            Name = className,
            Description = $"Descripción de {className}"
        };

        dbContext.CharacterClasses.Add(characterClass);

        await dbContext.SaveChangesAsync();

        _testContext.ResourceId = characterClass.Id;
    }

    [Given("existen las clases {string} y {string}")]
    public async Task CreateClassesAsync(
        string firstClass,
        string secondClass)
    {
        await CreateClassAsync(firstClass);
        await CreateClassAsync(secondClass);
    }

    [Given("tengo datos para crear una clase con nombre {string}")]
    [Given("tengo datos para editarla con nombre {string}")]
    public void PrepareClassRequest(string className)
    {
        _testContext.RequestBody = new CharacterClassRequest(
            className,
            $"Descripción de {className}");
    }

    [Given("tengo datos para crear una clase sin nombre")]
    public void PrepareClassWithoutName()
    {
        _testContext.RequestBody = new CharacterClassRequest(
            null,
            "Clase sin nombre");
    }

    [Given("tengo datos para editarla con nombre vacío")]
    public void PrepareClassWithEmptyName()
    {
        PrepareClassRequest(string.Empty);
    }

    [When(@"^hago un (GET|PUT|DELETE) a /api/v1/classes/\{id\} de ""([^""]+)""$")]
    public async Task SendClassRequestAsync(
        string httpMethod,
        string className)
    {
        var characterClass = await FindClassAsync(className);

        Assert.NotNull(characterClass);

        //get the real ID 
        _testContext.ResourceId = characterClass.Id;

        var route = $"/api/v1/classes/{characterClass.Id}";

        _testContext.Response?.Dispose();

        _testContext.Response = httpMethod switch
        {
            "GET" => await _testContext.Client.GetAsync(route),

            "PUT" => await _testContext.Client.PutAsJsonAsync(
                route,
                _testContext.RequestBody),

            "DELETE" => await _testContext.Client.DeleteAsync(route),

            _ => throw new InvalidOperationException(
                "Unsupported HTTP method.")
        };
    }

    [Then("debería ver las clases {string} y {string}")]
    public async Task CheckClassListAsync(
        string firstClass,
        string secondClass)
    {
        var classList = await _testContext
            .ReadResponseAsync<List<CharacterClassResponse>>();

        Assert.Equal(2, classList.Count);

        Assert.Contains(
            classList,
            characterClass => characterClass.Name == firstClass);

        Assert.Contains(
            classList,
            characterClass => characterClass.Name == secondClass);
    }

    [Then("debería ver el nombre y la descripción de la clase")]
    public async Task CheckClassDetailsAsync()
    {
        var response = await _testContext
            .ReadResponseAsync<CharacterClassResponse>();

        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        var characterClass = await dbContext.CharacterClasses
            .AsNoTracking()
            .SingleAsync(characterClass =>
                characterClass.Id == _testContext.ResourceId);

        Assert.Equal(characterClass.Id, response.Id);
        Assert.Equal(characterClass.Name, response.Name);
        Assert.Equal(characterClass.Description, response.Description);
    }

    [Then("la clase {string} debería existir en la base de datos")]
    [Then("la clase {string} debería seguir existiendo en la base de datos")]
    public async Task CheckClassExistsAsync(string className)
    {
        var characterClass = await FindClassAsync(className);

        Assert.NotNull(characterClass);
    }

    [Then("la clase {string} no debería existir en la base de datos")]
    public async Task CheckClassDoesNotExistAsync(string className)
    {
        var characterClass = await FindClassAsync(className);

        Assert.Null(characterClass);
    }

    [Then("en la base de datos la clase debería llamarse {string}")]
    [Then("en la base de datos la clase debería seguir llamándose {string}")]
    public async Task CheckClassNameAsync(string expectedName)
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        //check the same record
        var characterClass = await dbContext.CharacterClasses
            .AsNoTracking()
            .SingleAsync(characterClass =>
                characterClass.Id == _testContext.ResourceId);

        Assert.Equal(expectedName, characterClass.Name);
    }

    private async Task<CharacterClass?> FindClassAsync(
        string className)
    {
        using var scope = _testContext.Factory.Services
            .CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        return await dbContext.CharacterClasses
            .AsNoTracking()
            .SingleOrDefaultAsync(characterClass =>
                characterClass.Name == className);
    }

    [Given("existen las clases {string}, {string}, {string} y {string}")]
    public async Task CreateFourClassesAsync(
        string firstClass,
        string secondClass,
        string thirdClass,
        string fourthClass)
    {
        await CreateClassesAsync(firstClass, secondClass);
        await CreateClassesAsync(thirdClass, fourthClass);
    }

    [Then("la clase {string} debería seguir existiendo")]
    public async Task CheckClassStillExistsAsync(string className)
    {
        await CheckClassExistsAsync(className);
    }
}