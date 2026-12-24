using Armory.Api.DTOs;
using Armory.Api.Resources;

namespace Armory.Api.Validators;

public static class TextValidator
{
    //classes and weapons use same text validations
    public static List<ApiError> Validate(
        string name,
        string? description,
        int maxNameLength,
        int maxDescriptionLength
    )
    {
        var validationErrors = new List<ApiError>();

        if (string.IsNullOrWhiteSpace(name))
        {
            validationErrors.Add(new ApiError(
                "name",
                ErrorMessages.Get("NameRequired")
            ));
        }
        else if (name.Length > maxNameLength)
        {
            validationErrors.Add(new ApiError(
                "name",
                string.Format(
                    ErrorMessages.Get("NameTooLong"),
                    maxNameLength
                )
            ));
        }

        if (description is not null &&
            description.Length > maxDescriptionLength)
        {
            validationErrors.Add(new ApiError(
                "description",
                string.Format(
                    ErrorMessages.Get("DescriptionTooLong"),
                    maxDescriptionLength
                )
            ));
        }

        return validationErrors;
    }
}