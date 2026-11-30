using System.Diagnostics;
using FishingManager.Data;
using FishingManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FishingManager.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            WaterBodiesCount = await _db.WaterBodies.CountAsync(),
            AnglersCount = await _db.Anglers.CountAsync(),
            TripsCount = await _db.FishingTrips.CountAsync(),
            TotalKg = await _db.FishingTrips.SumAsync(t => (decimal?)t.TotalWeightKg) ?? 0m,
            LatestTrips = await _db.FishingTrips
                .Include(t => t.Angler)
                .Include(t => t.WaterBody)
                .OrderByDescending(t => t.TripDate)
                .Take(3)
                .AsNoTracking()
                .ToListAsync()
        };
        return View(model);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}