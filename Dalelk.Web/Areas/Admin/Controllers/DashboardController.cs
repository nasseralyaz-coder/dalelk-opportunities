using Dalelk.Web.Data;
using Dalelk.Web.Models;
using Dalelk.Web.Models.Enums;
using Dalelk.Web.Models.ViewModels.Admin;
using Dalelk.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dalelk.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : AdminBaseController
{
    public DashboardController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
        : base(context, userManager, imageUploadService)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            TotalUsers = await Context.Users.CountAsync(),
            TotalJobSeekerPosts = await Context.JobSeekerPosts.CountAsync(),
            PendingJobSeekerPosts = await Context.JobSeekerPosts.CountAsync(p => p.Status == PostStatus.Pending),
            TotalEmployeeRequests = await Context.EmployeeRequests.CountAsync(),
            PendingEmployeeRequests = await Context.EmployeeRequests.CountAsync(r => r.Status == PostStatus.Pending),
            TotalMarketingAds = await Context.MarketingAds.CountAsync(),
            ActiveMarketingAds = await Context.MarketingAds.CountAsync(a => a.Status == MarketingAdStatus.Active),
            TotalJobCategories = await Context.JobCategories.CountAsync(),
            TotalMarketingCategories = await Context.MarketingCategories.CountAsync(),
            TotalCities = await Context.Cities.CountAsync()
        };

        return View(model);
    }
}
