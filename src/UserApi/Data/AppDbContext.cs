using Microsoft.EntityFrameworkCore;
using UserApi.Models;

namespace UserApi.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Phone> Phones => Set<Phone>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Name).IsRequired().HasMaxLength(100);
            entity.Property(user => user.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.PasswordHash).IsRequired();

            entity.HasMany(user => user.Phones)
                .WithOne(phone => phone.User)
                .HasForeignKey(phone => phone.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Phone>(entity =>
        {
            entity.HasKey(phone => phone.Id);
            entity.Property(phone => phone.Number).IsRequired().HasMaxLength(20);
            entity.Property(phone => phone.CityCode).HasMaxLength(5);
            entity.Property(phone => phone.CountryCode).HasMaxLength(5);
        });
    }
}
