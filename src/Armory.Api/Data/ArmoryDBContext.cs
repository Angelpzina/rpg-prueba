using Armory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Armory.Api.Data;

public class ArmoryDbContext : DbContext
{
    public ArmoryDbContext(
        DbContextOptions<ArmoryDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Rarity> Rarities => Set<Rarity>();
    public DbSet<CharacterClass> CharacterClasses => Set<CharacterClass>();
    public DbSet<Weapon> Weapons => Set<Weapon>();
    public DbSet<WeaponClass> WeaponClasses => Set<WeaponClass>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rarity>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Id)
                .ValueGeneratedNever();

            entity.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(r => r.Name)
                .IsUnique();

            entity.Property(r => r.MinPrice)
                .HasPrecision(10, 2);

            entity.Property(r => r.MaxPrice)
                .HasPrecision(10, 2);
        });

        modelBuilder.Entity<CharacterClass>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(c => c.Name)
                .IsUnique();

            entity.Property(c => c.Description)
                .HasMaxLength(200);
        });

        modelBuilder.Entity<Weapon>(entity =>
        {
            entity.HasKey(w => w.Id);

            entity.Property(w => w.Name)
                .IsRequired()
                .HasMaxLength(50);

            // Only active weapons must have unique names.
            entity.HasIndex(w => w.Name)
                .IsUnique()
                .HasFilter("\"IsActive\" = true");

            entity.Property(w => w.Description)
                .HasMaxLength(200);

            entity.Property(w => w.Price)
                .HasPrecision(10, 2);

            entity.Property(w => w.IsActive)
                .HasDefaultValue(true);

            entity.HasOne(w => w.Rarity)
                .WithMany()
                .HasForeignKey(w => w.RarityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WeaponClass>(entity =>
        {
            entity.HasKey(wc => new
            {
                wc.WeaponId,
                wc.ClassId
            });

            entity.HasOne(wc => wc.Weapon)
                .WithMany(w => w.WeaponClasses)
                .HasForeignKey(wc => wc.WeaponId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(wc => wc.CharacterClass)
                .WithMany()
                .HasForeignKey(wc => wc.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}