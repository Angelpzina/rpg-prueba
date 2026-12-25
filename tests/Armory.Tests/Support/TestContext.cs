using System.Text.Json;

namespace Armory.Tests.Support;

public class TestContext
{
    private static readonly JsonSerializerOptions _jsonOptions =
        new(JsonSerializerDefaults.Web);

    public ArmoryApiFactory Factory { get; } = new();

    public HttpClient Client { get; }

    public HttpResponseMessage? Response { get; set; }

    public object? RequestBody { get; set; }

    public int ResourceId { get; set; }

    public TestContext()
    {
        Client = Factory.CreateClient();
    }

    public async Task<T> ReadResponseAsync<T>()
    {
        if (Response is null)
        {
            throw new InvalidOperationException(
                "No API response available.");
        }

        //read the body as text for use in multiple steps
        var responseBody = await Response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<T>(
            responseBody,
            _jsonOptions
        ) ?? throw new InvalidOperationException(
            "The response body is empty.");
    }
}

