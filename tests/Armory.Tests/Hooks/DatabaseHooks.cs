using Armory.Api.Data;
using Armory.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

namespace Armory.Tests.Hooks;

[Binding]
public class DatabaseHooks
{
    private readonly TestContext _testContext;

    public DatabaseHooks(TestContext testContext)
    {
        _testContext = testContext;
    }

    [BeforeScenario]
    public async Task PrepareDatabaseAsync()
    {
        using var scope = _testContext.Factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ArmoryDbContext>();

        //double check the database before deleting anything
        if (dbContext.Database.GetDbConnection().Database != "armory_test")
        {
            throw new InvalidOperationException(
                "Cannot reset a database other than armory_test.");
        }

        //apply any migrations
        await dbContext.Database.MigrateAsync();

        //clean previous data without removing the rarity catalog
        await dbContext.Database.ExecuteSqlRawAsync("""
            TRUNCATE TABLE
                "WeaponClasses",
                "Weapons",
                "CharacterClasses"
            RESTART IDENTITY;
            """);
    }

    [AfterScenario]
    public async Task CleanUpAsync()
    {
        _testContext.Response?.Dispose();
        _testContext.Client.Dispose();

        await _testContext.Factory.DisposeAsync();
    }
}