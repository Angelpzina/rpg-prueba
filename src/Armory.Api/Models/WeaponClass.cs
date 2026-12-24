namespace Armory.Api.Models;

public class WeaponClass
{
    public int WeaponId {get; set;}
    public int ClassId {get; set;}
    public Weapon Weapon {get; set;} = null!;
    public CharacterClass CharacterClass {get; set;} = null!;
}