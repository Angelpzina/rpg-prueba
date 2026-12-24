using System.Resources;

namespace Armory.Api.Resources;

public static class ErrorMessages
{
    private static readonly ResourceManager _resourceManager = new(
        "Armory.Api.Resources.ErrorMessages",
        typeof(ErrorMessages).Assembly
    );

    public static string Get(string messageKey)
    {
        return _resourceManager.GetString(messageKey)
            ?? throw new InvalidOperationException(
                $"Resource message not found: {messageKey}"
            );
    }
}