using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Radabei.Api.Controllers;
using Radabei.Api.Data;
using Radabei.Api.Dtos;
using Radabei.Api.Models;

namespace Radabei.Api.Tests;

public class BusinessesControllerTests
{
    // Her test için hafızada yeni, boş bir sahte veritabanı kurar
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // rastgele isim = her test kendi veritabanını alır
            .Options;
        var db = new AppDbContext(options);
        db.Database.EnsureCreated(); // seed'deki 3 dükkânı içine koyar
        return db;
    }

    [Fact] // xUnit'e "bu bir test" der
    public async Task GetBusinesses_TypeRepair_IncludesRepairAndParts()
    {
        // Arrange (hazırla)
        var controller = new BusinessesController(CreateDb());

        // Act (çalıştır): ?type=Repair isteği atmışız gibi
        var result = await controller.GetBusinesses(null, BusinessType.Repair);

        // Assert (kontrol et)
        var ok = Assert.IsType<OkObjectResult>(result.Result);       // cevap 200 OK mi?
        var businesses = Assert.IsType<List<Business>>(ok.Value);    // içindeki liste
        // ___ 1: listede tam 2 dükkân olmalı
        Assert.Equal(2, businesses.Count);
        // ___ 2: listede adı "Veedel Velo" olan bir dükkân olmalı
        Assert.Contains(businesses, b => b.Name == "Veedel Velo");
    }
    [Fact]
    public async Task GetById_UnknownId_ReturnNotFound()
    {
        var controller = new BusinessesController(CreateDb());
        var result = await controller.GetById(999);
        Assert.IsType<NotFoundResult>(result.Result);

    }

    [Fact]
    public async Task Create_ValidRequestCreated()
    {
        var controller = new BusinessesController(CreateDb());
        var request = new CreateBusinessRequest
        {
            Name = "Test Werkstatt",
            Address = "Teststraße 1",
            City = "Köln",
            Latitude = 50.94,
            Longitude = 6.96,
            Type = BusinessType.Repair
        };

        var result = await controller.Create(request);
        Assert.IsType<CreatedAtActionResult>(result.Result);
    }

    [Fact]
    public async Task GetNearby_FromDom_RetunCloseFirst()
    {
        var controller = new BusinessesController(CreateDb());
        var result = await controller.GetNearBy(50.9413, 6.9583);   // Dom'dan bak

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsType<List<NearbyBusinessResponse>>(ok.Value);
        Assert.Equal(3, list.Count);                             // 3 dükkân
        Assert.Equal("Veedel Velo", list[0].Name);               // en yakın
        Assert.Equal("Rad Werkstatt Ehrenfeld", list[2].Name);   // en uzak
    }
}