using Armory.Api.Data;
using Armory.Api.DTOs;
using Armory.Api.Exceptions;
using Armory.Api.Models;
using Armory.Api.Resources;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Armory.Api.Services;

public class CharacterClassService
{
    private readonly ArmoryDbContext _dbContext;

    public CharacterClassService(ArmoryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<CharacterClassResponse>> GetClassesAsync()
    {
        //only reading data, no need to track changes
        return await _dbContext.CharacterClasses
            .AsNoTracking()
            .OrderBy(characterClass => characterClass.Id)
            .Select(characterClass => new CharacterClassResponse(
                characterClass.Id,
                characterClass.Name,
                characterClass.Description
            ))
            .ToListAsync();
    }

    public async Task<CharacterClassResponse> GetClassByIdAsync(int id)
    {
        var characterClass = await _dbContext.CharacterClasses
            .AsNoTracking()
            .FirstOrDefaultAsync(currentClass => currentClass.Id == id);

        if (characterClass is null)
        {
            throw ClassNotFound();
        }

        return ToResponse(characterClass);
    }

    public async Task<CharacterClassResponse> CreateClassAsync(
        CharacterClassRequest request
    )
    {
        var className = request.Name?.Trim() ?? string.Empty;
        var description = request.Description?.Trim();

        //validate all before adding the class to the DB
        await ValidateClassAsync(className, description);

        var characterClass = new CharacterClass
        {
            Name = className,
            Description = description
        };

        _dbContext.CharacterClasses.Add(characterClass);

        await SaveClassAsync();

        return ToResponse(characterClass);
    }

    public async Task<CharacterClassResponse> UpdateClassAsync(
        int id,
        CharacterClassRequest request
    )
    {
        var characterClass = await FindClassAsync(id);

        var className = request.Name?.Trim() ?? string.Empty;
        var description = request.Description?.Trim();

        //pass the current Id,we dont compare the class against itself
        await ValidateClassAsync(className, description, id);

        characterClass.Name = className;
        characterClass.Description = description;

        //EF is already tracking this class, no need to call Update
        await SaveClassAsync();

        return ToResponse(characterClass);
    }

    public async Task DeleteClassAsync(int id)
    {
        var characterClass = await FindClassAsync(id);

        //only active weapons count when checking if a class can be deleted
        var hasWeapons = await _dbContext.WeaponClasses
            .AnyAsync(weaponClass =>
                weaponClass.ClassId == id &&
                weaponClass.Weapon.IsActive
            );

        if (hasWeapons)
        {
            throw ClassHasWeapons();
        }

        //remove old relations from inactive weapons before deleting the class
        var inactiveRelations = await _dbContext.WeaponClasses
            .Where(weaponClass =>
                weaponClass.ClassId == id &&
                !weaponClass.Weapon.IsActive
            )
            .ToListAsync();

        _dbContext.WeaponClasses.RemoveRange(inactiveRelations);
        _dbContext.CharacterClasses.Remove(characterClass);

        try
        {
            //save both changes together
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException postgresError &&
            postgresError.SqlState == PostgresErrorCodes.ForeignKeyViolation
        )
        {
            throw ClassHasWeapons();
        }
    }

    private async Task ValidateClassAsync(
        string className,
        string? description,
        int? classId = null
    )
    {
        var validationErrors = new List<ApiError>();

        //this is for use the limits defined in our DB
        var classModel = _dbContext.Model
            .FindEntityType(typeof(CharacterClass))!;

        var maxNameLength = classModel
            .FindProperty(nameof(CharacterClass.Name))!
            .GetMaxLength()!.Value;

        var maxDescriptionLength = classModel
            .FindProperty(nameof(CharacterClass.Description))!
            .GetMaxLength()!.Value;

        if (string.IsNullOrWhiteSpace(className))
        {
            validationErrors.Add(new ApiError(
                "name",
                ErrorMessages.Get("NameRequired")
            ));
        }
        else if (className.Length > maxNameLength)
        {
            validationErrors.Add(new ApiError(
                "name",
                string.Format(
                    ErrorMessages.Get("NameTooLong"),
                    maxNameLength
                )
            ));
        }
        else
        {
            //PUT, exclude currently editing
            var nameExists = await _dbContext.CharacterClasses
                .AnyAsync(characterClass =>
                    characterClass.Name == className &&
                    (!classId.HasValue || characterClass.Id != classId.Value)
                );

            if (nameExists)
            {
                validationErrors.Add(new ApiError(
                    "name",
                    ErrorMessages.Get("NameAlreadyExists")
                ));
            }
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

        //return validation errors in the same response
        if (validationErrors.Count > 0)
        {
            throw new ApiException(
                StatusCodes.Status422UnprocessableEntity,
                validationErrors
            );
        }
    }

    private async Task<CharacterClass> FindClassAsync(int id)
    {
        //keep tracking enabled, PUT and DELETE modify the entity
        var characterClass = await _dbContext.CharacterClasses
            .FirstOrDefaultAsync(currentClass => currentClass.Id == id);

        return characterClass ?? throw ClassNotFound();
    }

    private async Task SaveClassAsync()
    {
        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException postgresError &&
            postgresError.SqlState == PostgresErrorCodes.UniqueViolation
        )
        {
            //request maybe have used the same name before we saved
            throw new ApiException(
                StatusCodes.Status422UnprocessableEntity,
                new List<ApiError>
                {
                    new ApiError(
                        "name",
                        ErrorMessages.Get("NameAlreadyExists")
                    )
                }
            );
        }
    }

    private static CharacterClassResponse ToResponse(
        CharacterClass characterClass
    )
    {
        return new CharacterClassResponse(
            characterClass.Id,
            characterClass.Name,
            characterClass.Description
        );
    }

    private static ApiException ClassNotFound()
    {
        return new ApiException(
            StatusCodes.Status404NotFound,
            new List<ApiError>
            {
                new ApiError(
                    null,
                    ErrorMessages.Get("ResourceNotFound")
                )
            }
        );
    }

    private static ApiException ClassHasWeapons()
    {
        return new ApiException(
            StatusCodes.Status422UnprocessableEntity,
            new List<ApiError>
            {
                new ApiError(
                    null,
                    ErrorMessages.Get("ClassHasWeapons")
                )
            }
        );
    }
}