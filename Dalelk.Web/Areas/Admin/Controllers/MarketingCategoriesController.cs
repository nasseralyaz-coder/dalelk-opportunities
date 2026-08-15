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
public class MarketingCategoriesController : AdminBaseController
{
    public MarketingCategoriesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
        : base(context, userManager, imageUploadService)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await Context.MarketingCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MarketingCategoryViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MarketingCategoryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var trimmedName = model.Name.Trim();

        if (await Context.MarketingCategories.AnyAsync(c => c.Name == trimmedName))
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            return View(model);
        }

        Context.MarketingCategories.Add(new MarketingCategory
        {
            Name = trimmedName,
            IsActive = model.IsActive
        });

        await Context.SaveChangesAsync();

        TempData["Success"] = "Category created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await Context.MarketingCategories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        var model = new MarketingCategoryViewModel
        {
            Id = category.Id,
            Name = category.Name,
            IsActive = category.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MarketingCategoryViewModel model)
    {
        var category = await Context.MarketingCategories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var trimmedName = model.Name.Trim();

        if (await Context.MarketingCategories.AnyAsync(c => c.Name == trimmedName && c.Id != id))
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            return View(model);
        }

        category.Name = trimmedName;
        category.IsActive = model.IsActive;

        await Context.SaveChangesAsync();

        TempData["Success"] = "Category updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await Context.MarketingCategories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        var inUse = await Context.MarketingAds.AnyAsync(a => a.MarketingCategoryId == id);

        if (inUse)
        {
            TempData["Error"] = "This category is used by existing advertisements and cannot be deleted. Deactivate it instead.";
            return RedirectToAction(nameof(Index));
        }

        Context.MarketingCategories.Remove(category);
        await Context.SaveChangesAsync();

        TempData["Success"] = "Category deleted.";
        return RedirectToAction(nameof(Index));
    }
}
