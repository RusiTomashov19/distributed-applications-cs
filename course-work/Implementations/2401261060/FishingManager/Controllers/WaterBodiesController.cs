using FishingManager.Data;
using FishingManager.Helpers;
using FishingManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FishingManager.Controllers;

public class WaterBodiesController : Controller
{
    private readonly ApplicationDbContext _db;

    public WaterBodiesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, WaterBodyType? type, string? sortOrder, int page = 1)
    {
        bool isLoggedIn = User.Identity?.IsAuthenticated == true;

        // Гостите не могат да търсят, сортират и странират
        if (!isLoggedIn)
        {
            search = null;
            type = null;
            sortOrder = null;
            page = 1;
        }

        var query = _db.WaterBodies.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(w => w.Name.Contains(search) || w.Region.Contains(search));
        }

        if (type.HasValue)
        {
            query = query.Where(w => w.Type == type.Value);
        }

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(w => w.Name),
            "area" => query.OrderBy(w => w.AreaHectares),
            "area_desc" => query.OrderByDescending(w => w.AreaHectares),
            "depth" => query.OrderBy(w => w.MaxDepthMeters),
            "depth_desc" => query.OrderByDescending(w => w.MaxDepthMeters),
            _ => query.OrderBy(w => w.Name)
        };

        ViewData["Search"] = search;
        ViewData["Type"] = type?.ToString();
        ViewData["SortOrder"] = sortOrder;
        ViewData["TypeValue"] = type.HasValue ? ((int)type.Value).ToString() : null;

        int pageSize = isLoggedIn ? 5 : 1000;
        var model = await PaginatedList<WaterBody>.CreateAsync(query.AsNoTracking(), page < 1 ? 1 : page, pageSize);
        return View(model);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var waterBody = await _db.WaterBodies
            .Include(w => w.FishingTrips).ThenInclude(t => t.Angler)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (waterBody == null) return NotFound();
        return View(waterBody);
    }
}