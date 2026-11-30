using FishingManager.Data;
using FishingManager.Helpers;
using FishingManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FishingManager.Controllers;

public class AnglersController : Controller
{
    private readonly ApplicationDbContext _db;

    public AnglersController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, bool? hasLicense, string? sortOrder, int page = 1)
    {
        bool isLoggedIn = User.Identity?.IsAuthenticated == true;

        if (!isLoggedIn)
        {
            search = null;
            hasLicense = null;
            sortOrder = null;
            page = 1;
        }

        var query = _db.Anglers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(a => a.FirstName.Contains(search) || a.LastName.Contains(search) || a.Email.Contains(search));
        }

        if (hasLicense.HasValue)
        {
            query = query.Where(a => a.HasLicense == hasLicense.Value);
        }

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(a => a.LastName).ThenByDescending(a => a.FirstName),
            "exp" => query.OrderBy(a => a.YearsOfExperience),
            "exp_desc" => query.OrderByDescending(a => a.YearsOfExperience),
            "catch" => query.OrderBy(a => a.TotalCatchKg),
            "catch_desc" => query.OrderByDescending(a => a.TotalCatchKg),
            _ => query.OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
        };

        ViewData["Search"] = search;
        ViewData["HasLicense"] = hasLicense?.ToString().ToLower();
        ViewData["SortOrder"] = sortOrder;

        int pageSize = isLoggedIn ? 5 : 1000;
        var model = await PaginatedList<Angler>.CreateAsync(query.AsNoTracking(), page < 1 ? 1 : page, pageSize);
        return View(model);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var angler = await _db.Anglers
            .Include(a => a.FishingTrips).ThenInclude(t => t.WaterBody)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (angler == null) return NotFound();
        return View(angler);
    }
}