using Dalelk.Web.Data;
using Dalelk.Web.Models;
using Dalelk.Web.Models.Enums;
using Dalelk.Web.Models.ViewModels.Marketing;
using Dalelk.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Dalelk.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class MarketingAdsController : AdminBaseController
{
    public MarketingAdsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
        : base(context, userManager, imageUploadService)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Index(MarketingAdStatus? status, string? keyword = null)
    {
        var query = Context.MarketingAds
            .Include(a => a.City)
            .Include(a => a.MarketingCategory)
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var searchTerm = keyword.Trim();
            query = query.Where(a =>
                a.Title.Contains(searchTerm)
                || a.CompanyName.Contains(searchTerm)
                || a.Description.Contains(searchTerm));
        }

        var ads = await query
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        ViewData["SelectedStatus"] = status;
        ViewData["Keyword"] = keyword;

        return View(ads);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var ad = await Context.MarketingAds
            .Include(a => a.City)
            .Include(a => a.MarketingCategory)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (ad is null)
        {
            return NotFound();
        }

        return View(ad);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new MarketingAdFormViewModel
        {
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Status = MarketingAdStatus.Draft
        };

        await PopulateFormSelectsAsync(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MarketingAdFormViewModel model)
    {
        await PopulateFormSelectsAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.EndDate.Date < model.StartDate.Date)
        {
            ModelState.AddModelError(nameof(model.EndDate), "End date cannot be before the start date.");
            return View(model);
        }

        string? imageUrl = null;

        try
        {
            imageUrl = await ImageUploadService.SaveImageAsync(model.Image, "marketing");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Image), ex.Message);
            return View(model);
        }

        var ad = new MarketingAd
        {
            MarketingCategoryId = model.MarketingCategoryId,
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            CompanyName = model.CompanyName.Trim(),
            CityId = model.CityId,
            ContactPhone = model.ContactPhone.Trim(),
            ImageUrl = imageUrl,
            StartDate = model.StartDate.Date,
            EndDate = model.EndDate.Date,
            Status = model.Status,
            CreatedAt = DateTime.UtcNow
        };

        Context.MarketingAds.Add(ad);
        try
        {
            await Context.SaveChangesAsync();
        }
        catch
        {
            ImageUploadService.DeleteImage(imageUrl);
            throw;
        }

        TempData["Success"] = "Advertisement created.";
        return RedirectToAction(nameof(Details), new { id = ad.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ad = await Context.MarketingAds.FindAsync(id);
        if (ad is null)
        {
            return NotFound();
        }

        var model = new MarketingAdFormViewModel
        {
            Id = ad.Id,
            MarketingCategoryId = ad.MarketingCategoryId,
            Title = ad.Title,
            Description = ad.Description,
            CompanyName = ad.CompanyName,
            CityId = ad.CityId,
            ContactPhone = ad.ContactPhone,
            ImageUrl = ad.ImageUrl,
            StartDate = ad.StartDate,
            EndDate = ad.EndDate,
            Status = ad.Status
        };

        await PopulateFormSelectsAsync(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MarketingAdFormViewModel model)
    {
        var ad = await Context.MarketingAds.FindAsync(id);
        if (ad is null)
        {
            return NotFound();
        }

        await PopulateFormSelectsAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.EndDate.Date < model.StartDate.Date)
        {
            ModelState.AddModelError(nameof(model.EndDate), "End date cannot be before the start date.");
            return View(model);
        }

        var imageUrl = ad.ImageUrl;

        try
        {
            if (model.Image is not null && model.Image.Length > 0)
            {
                imageUrl = await ImageUploadService.SaveImageAsync(model.Image, "marketing");
                ImageUploadService.DeleteImage(ad.ImageUrl);
            }
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Image), ex.Message);
            return View(model);
        }

        ad.MarketingCategoryId = model.MarketingCategoryId;
        ad.Title = model.Title.Trim();
        ad.Description = model.Description.Trim();
        ad.CompanyName = model.CompanyName.Trim();
        ad.CityId = model.CityId;
        ad.ContactPhone = model.ContactPhone.Trim();
        ad.ImageUrl = imageUrl;
        ad.StartDate = model.StartDate.Date;
        ad.EndDate = model.EndDate.Date;
        ad.Status = model.Status;
        ad.UpdatedAt = DateTime.UtcNow;

        await Context.SaveChangesAsync();

        TempData["Success"] = "Advertisement updated.";
        return RedirectToAction(nameof(Details), new { id = ad.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ad = await Context.MarketingAds.FindAsync(id);
        if (ad is null)
        {
            return NotFound();
        }

        ImageUploadService.DeleteImage(ad.ImageUrl);
        Context.MarketingAds.Remove(ad);
        await Context.SaveChangesAsync();

        TempData["Success"] = "Advertisement deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var ad = await Context.MarketingAds.FindAsync(id);
        if (ad is null)
        {
            return NotFound();
        }

        ad.Status = MarketingAdStatus.Active;
        ad.UpdatedAt = DateTime.UtcNow;
        await Context.SaveChangesAsync();

        TempData["Success"] = "Advertisement activated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var ad = await Context.MarketingAds.FindAsync(id);
        if (ad is null)
        {
            return NotFound();
        }

        ad.Status = MarketingAdStatus.Inactive;
        ad.UpdatedAt = DateTime.UtcNow;
        await Context.SaveChangesAsync();

        TempData["Success"] = "Advertisement deactivated.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateFormSelectsAsync(MarketingAdFormViewModel model)
    {
        model.MarketingCategories = await Context.MarketingCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();

        model.Cities = await Context.Cities
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();
    }
}
