using System.Diagnostics;
using Dalelk.Web.Data;
using Dalelk.Web.Models.Enums;
using Dalelk.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dalelk.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;

        var model = new HomeViewModel
        {
            LatestJobSeekerPosts = await _context.JobSeekerPosts
                .Include(p => p.City)
                .Include(p => p.JobCategory)
                .AsNoTracking()
                .Where(p => p.Status == PostStatus.Approved)
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .ToListAsync(),

            LatestEmployeeRequests = await _context.EmployeeRequests
                .Include(r => r.City)
                .Include(r => r.JobCategory)
                .AsNoTracking()
                .Where(r => r.Status == PostStatus.Approved)
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
                .ToListAsync(),

            LatestMarketingAds = await _context.MarketingAds
                .Include(a => a.City)
                .Include(a => a.MarketingCategory)
                .AsNoTracking()
                .Where(a => a.Status == MarketingAdStatus.Active
                    && a.StartDate.Date <= today
                    && a.EndDate.Date >= today)
                .OrderByDescending(a => a.CreatedAt)
                .Take(6)
                .ToListAsync()
        };

        return View(model);
    }

    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
