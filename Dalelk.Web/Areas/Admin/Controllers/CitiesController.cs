using Dalelk.Web.Data;
using Dalelk.Web.Models;
using Dalelk.Web.Models.ViewModels.Admin;
using Dalelk.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dalelk.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CitiesController : AdminBaseController
{
    public CitiesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
        : base(context, userManager, imageUploadService)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cities = await Context.Cities
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(cities);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CityViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CityViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var trimmedName = model.Name.Trim();

        if (await Context.Cities.AnyAsync(c => c.Name == trimmedName))
        {
            ModelState.AddModelError(nameof(model.Name), "A city with this name already exists.");
            return View(model);
        }

        Context.Cities.Add(new City
        {
            Name = trimmedName,
            IsActive = model.IsActive
        });

        await Context.SaveChangesAsync();

        TempData["Success"] = "City created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var city = await Context.Cities.FindAsync(id);
        if (city is null)
        {
            return NotFound();
        }

        var model = new CityViewModel
        {
            Id = city.Id,
            Name = city.Name,
            IsActive = city.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CityViewModel model)
    {
        var city = await Context.Cities.FindAsync(id);
        if (city is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var trimmedName = model.Name.Trim();

        if (await Context.Cities.AnyAsync(c => c.Name == trimmedName && c.Id != id))
        {
            ModelState.AddModelError(nameof(model.Name), "A city with this name already exists.");
            return View(model);
        }

        city.Name = trimmedName;
        city.IsActive = model.IsActive;

        await Context.SaveChangesAsync();

        TempData["Success"] = "City updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var city = await Context.Cities.FindAsync(id);
        if (city is null)
        {
            return NotFound();
        }

        var inUse = await Context.JobSeekerPosts.AnyAsync(p => p.CityId == id)
            || await Context.EmployeeRequests.AnyAsync(r => r.CityId == id)
            || await Context.MarketingAds.AnyAsync(a => a.CityId == id);

        if (inUse)
        {
            TempData["Error"] = "This city is used by existing content and cannot be deleted. Deactivate it instead.";
            return RedirectToAction(nameof(Index));
        }

        Context.Cities.Remove(city);
        await Context.SaveChangesAsync();

        TempData["Success"] = "City deleted.";
        return RedirectToAction(nameof(Index));
    }
}
