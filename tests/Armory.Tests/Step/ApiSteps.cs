using Armory.Tests.Support;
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
        _testContext.Response = await _testContext.Client
            .GetAsync(route);
    }

    [Then(@"^debería recibir status (\d+)$")]
    public void CheckStatusCode(int expectedStatusCode)
    {
        Assert.NotNull(_testContext.Response);

        Assert.Equal(
            expectedStatusCode,
            (int)_testContext.Response.StatusCode);
    }
}