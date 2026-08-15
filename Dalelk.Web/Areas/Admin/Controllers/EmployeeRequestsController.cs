using Dalelk.Web.Data;
using Dalelk.Web.Models;
using Dalelk.Web.Models.Enums;
using Dalelk.Web.Models.ViewModels.EmployeeRequests;
using Dalelk.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Dalelk.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class EmployeeRequestsController : AdminBaseController
{
    public EmployeeRequestsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
        : base(context, userManager, imageUploadService)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Index(PostStatus? status, string? keyword = null)
    {
        var query = Context.EmployeeRequests
            .Include(r => r.User)
            .Include(r => r.City)
            .Include(r => r.JobCategory)
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var searchTerm = keyword.Trim();
            query = query.Where(r =>
                r.Title.Contains(searchTerm)
                || r.OrganizationName.Contains(searchTerm)
                || r.Description.Contains(searchTerm)
                || (r.User != null && r.User.FullName.Contains(searchTerm)));
        }

        var requests = await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        ViewData["SelectedStatus"] = status;
        ViewData["Keyword"] = keyword;

        return View(requests);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var request = await Context.EmployeeRequests
            .Include(r => r.User)
            .Include(r => r.City)
            .Include(r => r.JobCategory)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request is null)
        {
            return NotFound();
        }

        return View(request);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var request = await Context.EmployeeRequests.FindAsync(id);
        if (request is null)
        {
            return NotFound();
        }

        request.Status = PostStatus.Approved;
        request.UpdatedAt = DateTime.UtcNow;
        await Context.SaveChangesAsync();

        TempData["Success"] = "Request approved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var request = await Context.EmployeeRequests.FindAsync(id);
        if (request is null)
        {
            return NotFound();
        }

        request.Status = PostStatus.Rejected;
        request.UpdatedAt = DateTime.UtcNow;
        await Context.SaveChangesAsync();

        TempData["Success"] = "Request rejected.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var request = await Context.EmployeeRequests.FindAsync(id);
        if (request is null)
        {
            return NotFound();
        }

        var model = new EmployeeRequestFormViewModel
        {
            Id = request.Id,
            Title = request.Title,
            OrganizationName = request.OrganizationName,
            Description = request.Description,
            Requirements = request.Requirements,
            JobCategoryId = request.JobCategoryId,
            CityId = request.CityId,
            WorkType = request.WorkType,
            Salary = request.Salary,
            ContactPhone = request.ContactPhone,
            ImageUrl = request.ImageUrl,
            Status = request.Status
        };

        await PopulateFormSelectsAsync(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmployeeRequestFormViewModel model)
    {
        var request = await Context.EmployeeRequests.FindAsync(id);
        if (request is null)
        {
            return NotFound();
        }

        await PopulateFormSelectsAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var imageUrl = request.ImageUrl;

        try
        {
            if (model.Image is not null && model.Image.Length > 0)
            {
                imageUrl = await ImageUploadService.SaveImageAsync(model.Image, "employee-requests");
                ImageUploadService.DeleteImage(request.ImageUrl);
            }
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Image), ex.Message);
            return View(model);
        }

        request.Title = model.Title.Trim();
        request.OrganizationName = model.OrganizationName.Trim();
        request.Description = model.Description.Trim();
        request.Requirements = model.Requirements.Trim();
        request.JobCategoryId = model.JobCategoryId;
        request.CityId = model.CityId;
        request.WorkType = model.WorkType;
        request.Salary = model.Salary;
        request.ContactPhone = model.ContactPhone.Trim();
        request.ImageUrl = imageUrl;
        request.Status = model.Status;
        request.UpdatedAt = DateTime.UtcNow;

        await Context.SaveChangesAsync();

        TempData["Success"] = "Request updated.";
        return RedirectToAction(nameof(Details), new { id = request.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var request = await Context.EmployeeRequests.FindAsync(id);
        if (request is null)
        {
            return NotFound();
        }

        ImageUploadService.DeleteImage(request.ImageUrl);
        Context.EmployeeRequests.Remove(request);
        await Context.SaveChangesAsync();

        TempData["Success"] = "Request deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateFormSelectsAsync(EmployeeRequestFormViewModel model)
    {
        model.JobCategories = await Context.JobCategories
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
