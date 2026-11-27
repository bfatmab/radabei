using Microsoft.EntityFrameworkCore;
using Radabei.Api.Models;

namespace Radabei.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Tipi DbSet<Business>, adı Businesses olan property, sonunda = null!;
    public DbSet<Business> Businesses { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Business>().HasData(
new Business
{
    Id = 1,
    Name = "Rad Werkstatt Ehrenfeld",
    Type = BusinessType.Repair,
    Address = "Venloer Straße 210",
    City = "Köln",
    Latitude = 50.9497,
    Longitude = 6.9180,
    Phone = "0221 1234567"
}, new Business
{
    Id = 2,
    Name = "Speiche & Kette",
    Type = BusinessType.Parts,
    Address = "Zülpicher Straße 45",
    City = "Köln",
    Latitude = 50.9295,
    Longitude = 6.9370,
    Website = "https://speiche-kette.example"
},

new Business
{
    Id = 3,
    Name = "Veedel Velo",
    Type = BusinessType.RepairAndParts,
    Address = "Severinstraße 120",
    City = "Köln",
    Latitude = 50.9265,
    Longitude = 6.9590
}
        );
    
    }
}