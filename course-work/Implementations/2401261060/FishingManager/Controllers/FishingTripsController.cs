using FishingManager.Data;
using FishingManager.Helpers;
using FishingManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FishingManager.Controllers;

public class FishingTripsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public FishingTripsController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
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

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadListsAsync();
        return View(new FishingTrip { TripDate = DateTime.Today, DurationHours = 1 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Title,TripDate,DurationHours,FishSpecies,FishCount,TotalWeightKg,BaitUsed,IsCatchAndRelease,Notes,AnglerId,WaterBodyId")] FishingTrip model,
        IFormFile? imageFile)
    {
        await ValidateTripAsync(model);

        var imgError = ImageHelper.Validate(imageFile);
        if (imgError != null) ModelState.AddModelError("", imgError);

        if (!ModelState.IsValid)
        {
            await LoadListsAsync(model);
            return View(model);
        }

        if (imageFile is { Length: > 0 })
            model.PhotoPath = await ImageHelper.SaveAsync(imageFile, _env, "trips");

        _db.FishingTrips.Add(model);
        await _db.SaveChangesAsync();
        await RecalculateAnglerTotalAsync(model.AnglerId);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var trip = await _db.FishingTrips.FindAsync(id);
        if (trip == null) return NotFound();
        await LoadListsAsync(trip);
        return View(trip);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Title,TripDate,DurationHours,FishSpecies,FishCount,TotalWeightKg,BaitUsed,IsCatchAndRelease,Notes,AnglerId,WaterBodyId")] FishingTrip model,
        IFormFile? imageFile)
    {
        if (id != model.Id) return NotFound();

        await ValidateTripAsync(model);

        var imgError = ImageHelper.Validate(imageFile);
        if (imgError != null) ModelState.AddModelError("", imgError);

        if (!ModelState.IsValid)
        {
            await LoadListsAsync(model);
            return View(model);
        }

        var entity = await _db.FishingTrips.FindAsync(id);
        if (entity == null) return NotFound();

        int oldAnglerId = entity.AnglerId;

        entity.Title = model.Title;
        entity.TripDate = model.TripDate;
        entity.DurationHours = model.DurationHours;
        entity.FishSpecies = model.FishSpecies;
        entity.FishCount = model.FishCount;
        entity.TotalWeightKg = model.TotalWeightKg;
        entity.BaitUsed = model.BaitUsed;
        entity.IsCatchAndRelease = model.IsCatchAndRelease;
        entity.Notes = model.Notes;
        entity.AnglerId = model.AnglerId;
        entity.WaterBodyId = model.WaterBodyId;

        if (imageFile is { Length: > 0 })
        {
            ImageHelper.Delete(entity.PhotoPath, _env);
            entity.PhotoPath = await ImageHelper.SaveAsync(imageFile, _env, "trips");
        }

        await _db.SaveChangesAsync();

        await RecalculateAnglerTotalAsync(entity.AnglerId);
        if (oldAnglerId != entity.AnglerId)
            await RecalculateAnglerTotalAsync(oldAnglerId);

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var trip = await _db.FishingTrips
            .Include(t => t.Angler)
            .Include(t => t.WaterBody)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (trip == null) return NotFound();
        return View(trip);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var trip = await _db.FishingTrips.FindAsync(id);
        if (trip == null) return NotFound();

        int anglerId = trip.AnglerId;

        ImageHelper.Delete(trip.PhotoPath, _env);
        _db.FishingTrips.Remove(trip);
        await _db.SaveChangesAsync();
        await RecalculateAnglerTotalAsync(anglerId);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadListsAsync(FishingTrip? trip = null)
    {
        var anglers = await _db.Anglers
            .OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
            .Select(a => new { a.Id, Name = a.FirstName + " " + a.LastName })
            .ToListAsync();

        ViewData["Anglers"] = new SelectList(anglers, "Id", "Name", trip?.AnglerId);
        ViewData["WaterBodiesList"] = new SelectList(
            await _db.WaterBodies.OrderBy(w => w.Name).ToListAsync(), "Id", "Name", trip?.WaterBodyId);
    }

    private async Task ValidateTripAsync(FishingTrip model)
    {
        if (!await _db.Anglers.AnyAsync(a => a.Id == model.AnglerId))
            ModelState.AddModelError(nameof(model.AnglerId), "Избери риболовец.");

        if (!await _db.WaterBodies.AnyAsync(w => w.Id == model.WaterBodyId))
            ModelState.AddModelError(nameof(model.WaterBodyId), "Избери водоем.");

        if (model.TripDate.Date > DateTime.Today)
            ModelState.AddModelError(nameof(model.TripDate), "Датата не може да е в бъдещето.");
    }

    private async Task RecalculateAnglerTotalAsync(int anglerId)
    {
        var angler = await _db.Anglers.FindAsync(anglerId);
        if (angler == null) return;

        angler.TotalCatchKg = (double)await _db.FishingTrips
            .Where(t => t.AnglerId == anglerId)
            .SumAsync(t => (decimal?)t.TotalWeightKg ?? 0m);

        await _db.SaveChangesAsync();
    }
}