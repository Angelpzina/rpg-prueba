
using Armory.Api.Data;
using Armory.Api.DTOs;
using Armory.Api.Exceptions;
using Armory.Api.Models;
using Armory.Api.Resources;
using Armory.Api.Validators;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Npgsql;

namespace Armory.Api.Services;

public class WeaponService
{
    private readonly ArmoryDbContext _dbContext;

    public WeaponService(ArmoryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResponse<WeaponResponse>> GetWeaponsAsync(
        WeaponQuery filters
    )
    {
        ValidatePagination(filters);

        //start with active weapons
        var weaponQuery = _dbContext.Weapons
            .AsNoTracking()
            .Where(weapon => weapon.IsActive);

        //add each filter only if the user give it
        if (!string.IsNullOrWhiteSpace(filters.Name))
        {
            var weaponName = filters.Name.Trim().ToLower();

            weaponQuery = weaponQuery.Where(weapon =>
                weapon.Name.ToLower().Contains(weaponName)
            );
        }

        if (filters.ClassId.HasValue)
        {
            weaponQuery = weaponQuery.Where(weapon =>
                weapon.WeaponClasses.Any(weaponClass =>
                    weaponClass.ClassId == filters.ClassId.Value
                )
            );
        }

        if (filters.RarityId.HasValue)
        {
            weaponQuery = weaponQuery.Where(weapon =>
                weapon.RarityId == filters.RarityId.Value
            );
        }

        //count all matching weapons before Skip and Take
        var totalCount = await weaponQuery.CountAsync();

        var recordsToSkip =
            ((long)filters.Page - 1) * filters.PageSize;

        //avoid an invalid when requesting a very large page
        if (recordsToSkip >= totalCount)
        {
            return new PagedResponse<WeaponResponse>(
                new List<WeaponResponse>(),
                filters.Page,
                filters.PageSize,
                totalCount
            );
        }

        //order by ID to keep pagination 
        var pagedQuery = weaponQuery
            .OrderBy(weapon => weapon.Id)
            .Skip((int)recordsToSkip)
            .Take(filters.PageSize);

        var weaponList = await SelectWeaponResponse(pagedQuery)
            .ToListAsync();

        return new PagedResponse<WeaponResponse>(
            weaponList,
            filters.Page,
            filters.PageSize,
            totalCount
        );
    }

    public async Task<WeaponResponse> GetWeaponByIdAsync(int id)
    {
        var weaponQuery = _dbContext.Weapons
            .AsNoTracking()
            .Where(weapon =>
                weapon.Id == id && weapon.IsActive
            );

        var weapon = await SelectWeaponResponse(weaponQuery)
            .FirstOrDefaultAsync();

        //inactive weapons are treated as non-existent
        if (weapon is null)
        {
            throw WeaponNotFound();
        }

        return weapon;
    }

    public async Task<WeaponResponse> CreateWeaponAsync(
        WeaponRequest request
    )
    {
        //validate everything before creating the weapon
        await ValidateWeaponAsync(request);

        var weapon = new Weapon
        {
            Name = request.Name!.Trim(),
            Description = request.Description?.Trim(),
            Price = request.Price!.Value,
            RarityId = request.RarityId!.Value,
            IsActive = true
        };

        //EF assigns the WeaponId when saving the new weapon
        foreach (var classId in request.Classes!)
        {
            weapon.WeaponClasses.Add(new WeaponClass
            {
                ClassId = classId
            });
        }

        _dbContext.Weapons.Add(weapon);

        //save the weapon and relations together
        await SaveWeaponAsync();

        return await GetWeaponByIdAsync(weapon.Id);
    }

    public async Task<WeaponResponse> UpdateWeaponAsync(
        int id,
        WeaponRequest request
    )
    {
        var weapon = await FindWeaponAsync(id);

        //same validations as POST, exclude the current weapon
        await ValidateWeaponAsync(request, id);

        weapon.Name = request.Name!.Trim();
        weapon.Description = request.Description?.Trim();
        weapon.Price = request.Price!.Value;
        weapon.RarityId = request.RarityId!.Value;

        var requestedClassIds = request.Classes!.ToHashSet();

        //remove only the classes that are no longer assigned
        var relationsToRemove = weapon.WeaponClasses
            .Where(weaponClass =>
                !requestedClassIds.Contains(weaponClass.ClassId)
            )
            .ToList();

        foreach (var weaponClass in relationsToRemove)
        {
            weapon.WeaponClasses.Remove(weaponClass);
            _dbContext.WeaponClasses.Remove(weaponClass);
        }

        var currentClassIds = weapon.WeaponClasses
            .Select(weaponClass => weaponClass.ClassId)
            .ToHashSet();

        //keep existing relations, no insert them again
        foreach (var classId in requestedClassIds)
        {
            if (!currentClassIds.Contains(classId))
            {
                weapon.WeaponClasses.Add(new WeaponClass
                {
                    WeaponId = weapon.Id,
                    ClassId = classId
                });
            }
        }

        //EF is already tracking the weapon and relations
        await SaveWeaponAsync();

        return await GetWeaponByIdAsync(weapon.Id);
    }

    public async Task DeleteWeaponAsync(int id)
    {
        var weapon = await FindWeaponAsync(id);

        //soft delete, but keep the weapon in the DB
        weapon.IsActive = false;

        await _dbContext.SaveChangesAsync();
    }

    private async Task<Weapon> FindWeaponAsync(int id)
    {
        //load the relations because PUT may need to change them
        var weapon = await _dbContext.Weapons
            .Include(weapon => weapon.WeaponClasses)
            .FirstOrDefaultAsync(weapon =>
                weapon.Id == id && weapon.IsActive
            );

        return weapon ?? throw WeaponNotFound();
    }

    private async Task ValidateWeaponAsync(
        WeaponRequest request,
        int? weaponId = null
    )
    {
        var weaponName = request.Name?.Trim() ?? string.Empty;
        var description = request.Description?.Trim();

        //use the length limits already defined in our DB model
        var weaponModel = _dbContext.Model
            .FindEntityType(typeof(Weapon))!;

        var maxNameLength = weaponModel
            .FindProperty(nameof(Weapon.Name))!
            .GetMaxLength()!.Value;

        var maxDescriptionLength = weaponModel
            .FindProperty(nameof(Weapon.Description))!
            .GetMaxLength()!.Value;

        //same text validations as character classes
        var validationErrors = TextValidator.Validate(
            weaponName,
            description,
            maxNameLength,
            maxDescriptionLength
        );

        //check for duplicates only if the name is valid
        //inactive weapons dont count as duplicates
        if (!validationErrors.Any(error => error.Field == "name"))
        {
            var nameExists = await _dbContext.Weapons
                .AnyAsync(weapon =>
                    weapon.IsActive &&
                    weapon.Name == weaponName &&
                    (!weaponId.HasValue ||
                        weapon.Id != weaponId.Value)
                );

            if (nameExists)
            {
                validationErrors.Add(new ApiError(
                    "name",
                    ErrorMessages.Get("NameAlreadyExists")
                ));
            }
        }

        //get the rarity rules from the DB, not hardcoded
        var rarity = await _dbContext.Rarities
            .AsNoTracking()
            .FirstOrDefaultAsync(rarity =>
                rarity.Id == request.RarityId
            );

        if (rarity is null)
        {
            validationErrors.Add(new ApiError(
                "rarityId",
                ErrorMessages.Get("InvalidRarity")
            ));
        }

        if (!request.Price.HasValue)
        {
            validationErrors.Add(new ApiError(
                "price",
                ErrorMessages.Get("PriceRequired")
            ));
        }
        else
        {
            var price = request.Price.Value;

            //validate decimals before PostgreSQL rounds the price
            if (decimal.Round(price, 2) != price)
            {
                validationErrors.Add(new ApiError(
                    "price",
                    ErrorMessages.Get("InvalidPriceDecimals")
                ));
            }

            //both price limits come from the selected rarity
            if (rarity is not null &&
                (price < rarity.MinPrice || price > rarity.MaxPrice))
            {
                validationErrors.Add(new ApiError(
                    "price",
                    string.Format(
                        CultureInfo.InvariantCulture,
                        ErrorMessages.Get("PriceOutOfRange"),
                        rarity.MinPrice,
                        rarity.MaxPrice,
                        rarity.Name
                    )
                ));
            }
        }

        var classIds = request.Classes ?? new List<int>();

        if (classIds.Count == 0)
        {
            validationErrors.Add(new ApiError(
                "classes",
                ErrorMessages.Get("ClassesRequired")
            ));
        }
        else
        {
            var uniqueClassIds = classIds.Distinct().ToList();

            //avoid duplicate relations in the intermediate table
            if (uniqueClassIds.Count != classIds.Count)
            {
                validationErrors.Add(new ApiError(
                    "classes",
                    ErrorMessages.Get("DuplicateClasses")
                ));
            }

            //check all requested classes in a single query
            var existingClassesCount = await _dbContext.CharacterClasses
                .CountAsync(characterClass =>
                    uniqueClassIds.Contains(characterClass.Id)
                );

            if (existingClassesCount != uniqueClassIds.Count)
            {
                validationErrors.Add(new ApiError(
                    "classes",
                    ErrorMessages.Get("InvalidClasses")
                ));
            }

            //null, the rarity has no class limit
            if (rarity is not null &&
                rarity.MaxClasses.HasValue &&
                uniqueClassIds.Count > rarity.MaxClasses.Value)
            {
                var maxClasses = rarity.MaxClasses.Value;
                var classLabel = maxClasses == 1 ? "clase" : "clases";

                validationErrors.Add(new ApiError(
                    "classes",
                    string.Format(
                        ErrorMessages.Get("MaxClassesExceeded"),
                        rarity.Name,
                        maxClasses,
                        classLabel
                    )
                ));
            }
        }

        //return all errors together, dont save anything
        if (validationErrors.Count > 0)
        {
            throw new ApiException(
                StatusCodes.Status422UnprocessableEntity,
                validationErrors
            );
        }
    }

    private async Task SaveWeaponAsync()
    {
        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException postgresError &&
            postgresError.SqlState == PostgresErrorCodes.UniqueViolation &&
            postgresError.ConstraintName == "IX_Weapons_Name"
        )
        {
            //another request maybe have saved the same name first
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

    private static IQueryable<WeaponResponse> SelectWeaponResponse(
        IQueryable<Weapon> weaponQuery
    )
    {
        //same response for both GET endpoints
        //get rarity and class names from the DB
        return weaponQuery.Select(weapon => new WeaponResponse(
            weapon.Id,
            weapon.Name,
            weapon.Description,
            weapon.Price,
            new RaritySummary(
                weapon.Rarity.Id,
                weapon.Rarity.Name
            ),
            weapon.WeaponClasses
                .OrderBy(weaponClass => weaponClass.ClassId)
                .Select(weaponClass => new CharacterClassSummary(
                    weaponClass.CharacterClass.Id,
                    weaponClass.CharacterClass.Name
                ))
                .ToList()
        ));
    }

    private static void ValidatePagination(WeaponQuery filters)
    {
        var validationErrors = new List<ApiError>();

        if (filters.Page < 1)
        {
            validationErrors.Add(new ApiError(
                "page",
                ErrorMessages.Get("InvalidPage")
            ));
        }

        if (filters.PageSize < 1)
        {
            validationErrors.Add(new ApiError(
                "pageSize",
                ErrorMessages.Get("InvalidPageSize")
            ));
        }

        if (validationErrors.Count > 0)
        {
            throw new ApiException(
                StatusCodes.Status422UnprocessableEntity,
                validationErrors
            );
        }
    }

    private static ApiException WeaponNotFound()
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
}
