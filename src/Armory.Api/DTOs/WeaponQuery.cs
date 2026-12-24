namespace Armory.Api.DTOs;

public class WeaponQuery
{
    //filters optional, can use more than one together
    public string? Name { get; set; }
    public int? ClassId { get; set; }
    public int? RarityId { get; set; }

    //default pagination
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}