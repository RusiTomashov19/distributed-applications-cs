using FishingManager.Data;
using FishingManager.Helpers;
using FishingManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FishingManager.Controllers;

public class WaterBodiesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public WaterBodiesController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index(string? search, WaterBodyType? type, string? sortOrder, int page = 1)
    {
        bool isLoggedIn = User.Identity?.IsAuthenticated == true;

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

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new WaterBody { EstablishedOn = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Name,Region,Type,AreaHectares,MaxDepthMeters,RequiresPermit,EstablishedOn,Description")] WaterBody model,
        IFormFile? imageFile)
    {
        var imgError = ImageHelper.Validate(imageFile);
        if (imgError != null) ModelState.AddModelError("", imgError);

        if (!ModelState.IsValid) return View(model);

        if (imageFile is { Length: > 0 })
            model.ImagePath = await ImageHelper.SaveAsync(imageFile, _env, "waterbodies");

        _db.WaterBodies.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var waterBody = await _db.WaterBodies.FindAsync(id);
        if (waterBody == null) return NotFound();
        return View(waterBody);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Region,Type,AreaHectares,MaxDepthMeters,RequiresPermit,EstablishedOn,Description")] WaterBody model,
        IFormFile? imageFile)
    {
        if (id != model.Id) return NotFound();

        var imgError = ImageHelper.Validate(imageFile);
        if (imgError != null) ModelState.AddModelError("", imgError);

        if (!ModelState.IsValid) return View(model);

        var entity = await _db.WaterBodies.FindAsync(id);
        if (entity == null) return NotFound();

        entity.Name = model.Name;
        entity.Region = model.Region;
        entity.Type = model.Type;
        entity.AreaHectares = model.AreaHectares;
        entity.MaxDepthMeters = model.MaxDepthMeters;
        entity.RequiresPermit = model.RequiresPermit;
        entity.EstablishedOn = model.EstablishedOn;
        entity.Description = model.Description;

        if (imageFile is { Length: > 0 })
        {
            ImageHelper.Delete(entity.ImagePath, _env);
            entity.ImagePath = await ImageHelper.SaveAsync(imageFile, _env, "waterbodies");
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var waterBody = await _db.WaterBodies.FirstOrDefaultAsync(w => w.Id == id);
        if (waterBody == null) return NotFound();
        return View(waterBody);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var waterBody = await _db.WaterBodies.FindAsync(id);
        if (waterBody == null) return NotFound();

        if (await _db.FishingTrips.AnyAsync(t => t.WaterBodyId == id))
        {
            ModelState.AddModelError("", "Водоемът има излети и не може да бъде изтрит.");
            return View(waterBody);
        }

        ImageHelper.Delete(waterBody.ImagePath, _env);
        _db.WaterBodies.Remove(waterBody);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}