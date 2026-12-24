using Armory.Api.Data;
using Armory.Api.DTOs;
using Armory.Api.Middleware;
using Armory.Api.Resources;
using Armory.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var dbConnectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing."
    );

builder.Services.AddDbContext<ArmoryDbContext>(dbOptions =>
    dbOptions.UseNpgsql(dbConnectionString)
);

//register the services used by controllers
builder.Services.AddScoped<RarityService>();
builder.Services.AddScoped<CharacterClassService>();

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(apiOptions =>
    {
        apiOptions.InvalidModelStateResponseFactory = actionContext =>
        {
            var validationErrors = actionContext.ModelState
                .Where(field => field.Value?.Errors.Count > 0)
                .Select(field => new ApiError(
                    string.IsNullOrEmpty(field.Key) || field.Key == "$"
                        ? null
                        : JsonNamingPolicy.CamelCase.ConvertName(
                            field.Key.TrimStart('$', '.')
                        ),
                    ErrorMessages.Get("InvalidValue")
                ))
                .ToList();

            return new UnprocessableEntityObjectResult(
                new ErrorResponse(validationErrors)
            );
        };
    });

builder.Services.AddOpenApi();
//new services used by our controllers
builder.Services.AddScoped<RarityService>();
builder.Services.AddScoped<CharacterClassService>();
builder.Services.AddScoped<WeaponService>();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();