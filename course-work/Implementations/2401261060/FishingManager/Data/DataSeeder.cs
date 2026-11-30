using FishingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace FishingManager.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.WaterBodies.AnyAsync()) return;

        var w1 = new WaterBody { Name = "Язовир Искър", Region = "София", Type = WaterBodyType.Reservoir, AreaHectares = 3000, MaxDepthMeters = 50, RequiresPermit = true, EstablishedOn = new DateTime(1954, 1, 1), Description = "Най-големият язовир в България." };
        var w2 = new WaterBody { Name = "Река Марица", Region = "Пловдив", Type = WaterBodyType.River, AreaHectares = 500, MaxDepthMeters = 6, RequiresPermit = false, EstablishedOn = new DateTime(1900, 1, 1), Description = "Най-голямата река в Южна България." };
        var w3 = new WaterBody { Name = "Язовир Копринка", Region = "Стара Загора", Type = WaterBodyType.Reservoir, AreaHectares = 1000, MaxDepthMeters = 30, RequiresPermit = true, EstablishedOn = new DateTime(1960, 1, 1), Description = "Известен с шарани и сомове." };
        var w4 = new WaterBody { Name = "Езеро Вая", Region = "Бургас", Type = WaterBodyType.Lake, AreaHectares = 280, MaxDepthMeters = 3, RequiresPermit = true, EstablishedOn = new DateTime(1950, 1, 1), Description = "Крайморско езеро край Бургас." };
        var w5 = new WaterBody { Name = "Черно море - Шабла", Region = "Добрич", Type = WaterBodyType.Sea, AreaHectares = 10000, MaxDepthMeters = 100, RequiresPermit = false, EstablishedOn = new DateTime(1900, 1, 1), Description = "Морски риболов от брега." };
        var w6 = new WaterBody { Name = "Язовир Студен кладенец", Region = "Кърджали", Type = WaterBodyType.Reservoir, AreaHectares = 1500, MaxDepthMeters = 70, RequiresPermit = true, EstablishedOn = new DateTime(1958, 1, 1), Description = "Красив язовир в Родопите." };

        var a1 = new Angler { FirstName = "Иван", LastName = "Петров", Email = "ivan@example.com", Phone = "+359888111222", BirthDate = new DateTime(1985, 5, 12), YearsOfExperience = 15, HasLicense = true, LicenseNumber = "BG-1001", TotalCatchKg = 320.5 };
        var a2 = new Angler { FirstName = "Георги", LastName = "Димитров", Email = "georgi@example.com", BirthDate = new DateTime(1992, 8, 3), YearsOfExperience = 6, HasLicense = true, LicenseNumber = "BG-1002", TotalCatchKg = 110 };
        var a3 = new Angler { FirstName = "Мария", LastName = "Колева", Email = "maria@example.com", Phone = "+359877333444", BirthDate = new DateTime(1990, 2, 20), YearsOfExperience = 3, HasLicense = false, TotalCatchKg = 25.4 };

        db.WaterBodies.AddRange(w1, w2, w3, w4, w5, w6);
        db.Anglers.AddRange(a1, a2, a3);

        db.FishingTrips.AddRange(
            new FishingTrip { Title = "Съботен шаран", TripDate = new DateTime(2026, 5, 9), DurationHours = 8, FishSpecies = "Шаран", FishCount = 3, TotalWeightKg = 14.5m, BaitUsed = "Царевица", IsCatchAndRelease = false, Angler = a1, WaterBody = w1 },
            new FishingTrip { Title = "Сом на Марица", TripDate = new DateTime(2026, 6, 14), DurationHours = 5, FishSpecies = "Сом", FishCount = 1, TotalWeightKg = 22m, BaitUsed = "Червеи", IsCatchAndRelease = true, Angler = a2, WaterBody = w2 },
            new FishingTrip { Title = "Пъстървова утрин", TripDate = new DateTime(2026, 7, 2), DurationHours = 4, FishSpecies = "Каракуда", FishCount = 7, TotalWeightKg = 5.2m, BaitUsed = "Хляб", IsCatchAndRelease = true, Angler = a3, WaterBody = w3 },
            new FishingTrip { Title = "Морска сутрин", TripDate = new DateTime(2026, 8, 20), DurationHours = 6, FishSpecies = "Лефер", FishCount = 4, TotalWeightKg = 6.8m, BaitUsed = "Скариди", IsCatchAndRelease = false, Angler = a1, WaterBody = w5 }
        );

        await db.SaveChangesAsync();
    }
}