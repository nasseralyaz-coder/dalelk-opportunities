using Dalelk.Web.Data;
using Dalelk.Web.Models;
using Dalelk.Web.Models.Enums;
using Dalelk.Web.Models.ViewModels.Marketing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Dalelk.Web.Controllers;

public class MarketingController : Controller
{
    private readonly ApplicationDbContext _context;

    public MarketingController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(MarketingSearchViewModel search)
    {
        var today = DateTime.Today;

        var query = _context.MarketingAds
            .Include(a => a.City)
            .Include(a => a.MarketingCategory)
            .AsNoTracking()
            .Where(a => a.Status == MarketingAdStatus.Active
                && a.StartDate.Date <= today
                && a.EndDate.Date >= today);

        if (search.MarketingCategoryId.HasValue)
        {
            query = query.Where(a => a.MarketingCategoryId == search.MarketingCategoryId.Value);
        }

        if (search.CityId.HasValue)
        {
            query = query.Where(a => a.CityId == search.CityId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search.Keyword))
        {
            var keyword = search.Keyword.Trim();
            query = query.Where(a =>
                a.Title.Contains(keyword)
                || a.CompanyName.Contains(keyword)
                || a.Description.Contains(keyword));
        }

        search.Results = await query
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        await PopulateSearchSelectsAsync(search);

        return View(search);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var today = DateTime.Today;

        var ad = await _context.MarketingAds
            .Include(a => a.City)
            .Include(a => a.MarketingCategory)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id
                && a.Status == MarketingAdStatus.Active
                && a.StartDate.Date <= today
                && a.EndDate.Date >= today);

        if (ad is null)
        {
            return NotFound();
        }

        return View(ad);
    }

    private async Task PopulateSearchSelectsAsync(MarketingSearchViewModel search)
    {
        search.MarketingCategories = await _context.MarketingCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();

        search.Cities = await _context.Cities
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();
    }
}
