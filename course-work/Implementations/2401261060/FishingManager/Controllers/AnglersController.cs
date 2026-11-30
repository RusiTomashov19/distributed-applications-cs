using FishingManager.Data;
using FishingManager.Helpers;
using FishingManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FishingManager.Controllers;

public class AnglersController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public AnglersController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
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

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new Angler { BirthDate = DateTime.Today.AddYears(-30) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("FirstName,LastName,Email,Phone,BirthDate,YearsOfExperience,HasLicense,LicenseNumber")] Angler model,
        IFormFile? imageFile)
    {
        ValidateAngler(model);

        var imgError = ImageHelper.Validate(imageFile);
        if (imgError != null) ModelState.AddModelError("", imgError);

        if (!ModelState.IsValid) return View(model);

        if (imageFile is { Length: > 0 })
            model.PhotoPath = await ImageHelper.SaveAsync(imageFile, _env, "anglers");

        _db.Anglers.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var angler = await _db.Anglers.FindAsync(id);
        if (angler == null) return NotFound();
        return View(angler);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,FirstName,LastName,Email,Phone,BirthDate,YearsOfExperience,HasLicense,LicenseNumber")] Angler model,
        IFormFile? imageFile)
    {
        if (id != model.Id) return NotFound();

        ValidateAngler(model);

        var imgError = ImageHelper.Validate(imageFile);
        if (imgError != null) ModelState.AddModelError("", imgError);

        if (!ModelState.IsValid) return View(model);

        var entity = await _db.Anglers.FindAsync(id);
        if (entity == null) return NotFound();

        entity.FirstName = model.FirstName;
        entity.LastName = model.LastName;
        entity.Email = model.Email;
        entity.Phone = model.Phone;
        entity.BirthDate = model.BirthDate;
        entity.YearsOfExperience = model.YearsOfExperience;
        entity.HasLicense = model.HasLicense;
        entity.LicenseNumber = model.LicenseNumber;

        if (imageFile is { Length: > 0 })
        {
            ImageHelper.Delete(entity.PhotoPath, _env);
            entity.PhotoPath = await ImageHelper.SaveAsync(imageFile, _env, "anglers");
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var angler = await _db.Anglers.FirstOrDefaultAsync(a => a.Id == id);
        if (angler == null) return NotFound();
        return View(angler);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var angler = await _db.Anglers.FindAsync(id);
        if (angler == null) return NotFound();

        if (await _db.FishingTrips.AnyAsync(t => t.AnglerId == id))
        {
            ModelState.AddModelError("", "Риболовецът има излети и не може да бъде изтрит.");
            return View(angler);
        }

        ImageHelper.Delete(angler.PhotoPath, _env);
        _db.Anglers.Remove(angler);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void ValidateAngler(Angler model)
    {
        var age = DateTime.Today.Year - model.BirthDate.Year;
        if (model.BirthDate.Date > DateTime.Today.AddYears(-age)) age--;

        if (age < 10 || age > 100)
            ModelState.AddModelError(nameof(model.BirthDate), "Възрастта трябва да е между 10 и 100 години.");

        if (model.HasLicense && string.IsNullOrWhiteSpace(model.LicenseNumber))
            ModelState.AddModelError(nameof(model.LicenseNumber), "Въведи номер на разрешителното.");
    }
}