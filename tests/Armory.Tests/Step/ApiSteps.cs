using Armory.Api.DTOs;
using Armory.Tests.Support;
using System.Net.Http.Json;
using Reqnroll;
using Xunit;

namespace Armory.Tests.StepDefinitions;

[Binding]
public class ApiSteps
{
    private readonly TestContext _testContext;

    public ApiSteps(TestContext testContext)
    {
        _testContext = testContext;
    }

    [When(@"^hago un GET a (\S+)$")]
    public async Task GetAsync(string route)
    {
        _testContext.Response?.Dispose();

        _testContext.Response = await _testContext.Client
            .GetAsync(route);
    }

    [When(@"^hago un POST a (\S+)$")]
    public async Task PostAsync(string route)
    {
        _testContext.Response?.Dispose();

        _testContext.Response = await _testContext.Client
            .PostAsJsonAsync(route, _testContext.RequestBody);
    }

    [Then(@"^debería recibir status (\d+)$")]
    public void CheckStatusCode(int expectedStatusCode)
    {
        Assert.NotNull(_testContext.Response);

        Assert.Equal(
            expectedStatusCode,
            (int)_testContext.Response.StatusCode);
    }

    [Then("debería recibir un error en el campo {string}")]
    public async Task CheckErrorFieldAsync(string field)
    {
        var errorResponse = await _testContext
            .ReadResponseAsync<ErrorResponse>();

        Assert.Contains(
            errorResponse.Errors,
            error => error.Field == field);
    }

    [Then("debería recibir el error {string} en el campo {string}")]
    public async Task CheckErrorMessageAsync(
        string message,
        string field)
    {
        var errorResponse = await _testContext
            .ReadResponseAsync<ErrorResponse>();

        //check both the field and the actual error message
        Assert.Contains(
            errorResponse.Errors,
            error => error.Field == field &&
                     error.Message == message);
    }
}