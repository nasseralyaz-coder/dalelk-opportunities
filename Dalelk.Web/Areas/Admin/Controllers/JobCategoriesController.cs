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
public class JobCategoriesController : AdminBaseController
{
    public JobCategoriesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
        : base(context, userManager, imageUploadService)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await Context.JobCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new JobCategoryViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JobCategoryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var trimmedName = model.Name.Trim();

        if (await Context.JobCategories.AnyAsync(c => c.Name == trimmedName))
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            return View(model);
        }

        Context.JobCategories.Add(new JobCategory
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
        var category = await Context.JobCategories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        var model = new JobCategoryViewModel
        {
            Id = category.Id,
            Name = category.Name,
            IsActive = category.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, JobCategoryViewModel model)
    {
        var category = await Context.JobCategories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var trimmedName = model.Name.Trim();

        if (await Context.JobCategories.AnyAsync(c => c.Name == trimmedName && c.Id != id))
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
        var category = await Context.JobCategories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        var inUse = await Context.JobSeekerPosts.AnyAsync(p => p.JobCategoryId == id)
            || await Context.EmployeeRequests.AnyAsync(r => r.JobCategoryId == id);

        if (inUse)
        {
            TempData["Error"] = "This category is used by existing posts and cannot be deleted. Deactivate it instead.";
            return RedirectToAction(nameof(Index));
        }

        Context.JobCategories.Remove(category);
        await Context.SaveChangesAsync();

        TempData["Success"] = "Category deleted.";
        return RedirectToAction(nameof(Index));
    }
}
