using FishingManager.Data;
using FishingManager.Helpers;
using FishingManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FishingManager.Controllers;

public class FishingTripsController : Controller
{
    private readonly ApplicationDbContext _db;

    public FishingTripsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, int? waterBodyId, string? sortOrder, int page = 1)
    {
        bool isLoggedIn = User.Identity?.IsAuthenticated == true;

        if (!isLoggedIn)
        {
            search = null;
            waterBodyId = null;
            sortOrder = null;
            page = 1;
        }

        var query = _db.FishingTrips
            .Include(t => t.Angler)
            .Include(t => t.WaterBody)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t => t.Title.Contains(search) || t.FishSpecies.Contains(search));
        }

        if (waterBodyId.HasValue)
        {
            query = query.Where(t => t.WaterBodyId == waterBodyId.Value);
        }

        query = sortOrder switch
        {
            "date" => query.OrderBy(t => t.TripDate),
            "weight" => query.OrderBy(t => t.TotalWeightKg),
            "weight_desc" => query.OrderByDescending(t => t.TotalWeightKg),
            "title" => query.OrderBy(t => t.Title),
            "title_desc" => query.OrderByDescending(t => t.Title),
            _ => query.OrderByDescending(t => t.TripDate)
        };

        ViewData["Search"] = search;
        ViewData["WaterBodyId"] = waterBodyId?.ToString();
        ViewData["SortOrder"] = sortOrder;
        ViewData["WaterBodies"] = await _db.WaterBodies.OrderBy(w => w.Name).AsNoTracking().ToListAsync();

        int pageSize = isLoggedIn ? 5 : 1000;
        var model = await PaginatedList<FishingTrip>.CreateAsync(query.AsNoTracking(), page < 1 ? 1 : page, pageSize);
        return View(model);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var trip = await _db.FishingTrips
            .Include(t => t.Angler)
            .Include(t => t.WaterBody)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trip == null) return NotFound();
        return View(trip);
    }
}