using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Armory.Tests.Support;

public class ArmoryApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<ArmoryApiFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var dbConnectionString = configuration
            .GetConnectionString("TestConnection")
            ?? throw new InvalidOperationException(
                "Test database connection string is missing.");

        var dbConnection = new NpgsqlConnectionStringBuilder(
            dbConnectionString);

        //using the test database
        if (dbConnection.Database != "armory_test")
        {
            throw new InvalidOperationException(
                "Tests must use the armory_test database.");
        }

        builder.UseEnvironment("Testing");

        //set the connection before starting API
        builder.UseSetting(
            "ConnectionStrings:DefaultConnection",
            dbConnectionString);
    }
}