namespace Armory.Api.Models;

public class Weapon

{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public string? Description {get; set;}
    public decimal Price {get; set;}
    public int RarityId {get; set;}
    public bool IsActive {get; set;} = true;
    public Rarity Rarity {get; set;} = null!;
    public ICollection<WeaponClass> WeaponClasses {get; set;} = new List<WeaponClass>();

}