using Armory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Armory.Api.Data;

public class ArmoryDbContext : DbContext
{
    public ArmoryDbContext(
        DbContextOptions<ArmoryDbContext> dboptions
    ) : base(dboptions)
    {
    }

    public DbSet<Rarity> Rarities => Set<Rarity>();
    public DbSet<CharacterClass> CharacterClasses => Set<CharacterClass>();
    public DbSet<Weapon> Weapons => Set<Weapon>();
    public DbSet<WeaponClass> WeaponClasses => Set<WeaponClass>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rarity>(rarityentity =>
        {
            rarityentity.HasKey(rarity => rarity.Id);

            rarityentity.Property(rarity => rarity.Id)
                .ValueGeneratedNever();

            rarityentity.Property(rarity => rarity.Name)
                .IsRequired()
                .HasMaxLength(50);

            rarityentity.HasIndex(rarity => rarity.Name)
                .IsUnique();

            rarityentity.Property(rarity => rarity.MinPrice)
                .HasPrecision(10, 2);

            rarityentity.Property(rarity => rarity.MaxPrice)
                .HasPrecision(10, 2);
        });

        modelBuilder.Entity<CharacterClass>(charactherentity =>
        {
            charactherentity.HasKey(characterclass => characterclass.Id);

            charactherentity.Property(characterclass => characterclass.Name)
                .IsRequired()
                .HasMaxLength(50);

            charactherentity.HasIndex(characterclass => characterclass.Name)
                .IsUnique();

            charactherentity.Property(characterclass => characterclass.Description)
                .HasMaxLength(200);
        });

        modelBuilder.Entity<Weapon>(weaponentity =>
        {
            weaponentity.HasKey(weapon => weapon.Id);

            weaponentity.Property(weapon => weapon.Name)
                .IsRequired()
                .HasMaxLength(50);

            // Only active weapons must have unique names.
            weaponentity.HasIndex(weapon => weapon.Name)
                .IsUnique()
                .HasFilter("\"IsActive\" = true");

            weaponentity.Property(weapon => weapon.Description)
                .HasMaxLength(200);

            weaponentity.Property(weapon => weapon.Price)
                .HasPrecision(10, 2);

            weaponentity.Property(weapon => weapon.IsActive)
                .HasDefaultValue(true);

            weaponentity.HasOne(weapon => weapon.Rarity)
                .WithMany()
                .HasForeignKey(weapon => weapon.RarityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WeaponClass>(weaponclassentity =>
        {
            weaponclassentity.HasKey(wc => new
            {
                wc.WeaponId,
                wc.ClassId
            });

            weaponclassentity.HasOne(wc => wc.Weapon)
                .WithMany(weapon => weapon.WeaponClasses)
                .HasForeignKey(weaponclass => weaponclass.WeaponId)
                .OnDelete(DeleteBehavior.Cascade);

            weaponclassentity.HasOne(weaponclass => weaponclass.CharacterClass)
                .WithMany()
                .HasForeignKey(weaponclass => weaponclass.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}