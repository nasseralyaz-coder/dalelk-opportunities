using Dalelk.Web.Data;
using Dalelk.Web.Models;
using Dalelk.Web.Models.Enums;
using Dalelk.Web.Models.ViewModels.JobSeekers;
using Dalelk.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Dalelk.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class JobSeekersController : AdminBaseController
{
    public JobSeekersController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
        : base(context, userManager, imageUploadService)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Index(PostStatus? status, string? keyword = null)
    {
        var query = Context.JobSeekerPosts
            .Include(p => p.User)
            .Include(p => p.City)
            .Include(p => p.JobCategory)
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var searchTerm = keyword.Trim();
            query = query.Where(p =>
                p.JobTitle.Contains(searchTerm)
                || p.Description.Contains(searchTerm)
                || (p.User != null && p.User.FullName.Contains(searchTerm)));
        }

        var posts = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        ViewData["SelectedStatus"] = status;
        ViewData["Keyword"] = keyword;

        return View(posts);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var post = await Context.JobSeekerPosts
            .Include(p => p.User)
            .Include(p => p.City)
            .Include(p => p.JobCategory)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post is null)
        {
            return NotFound();
        }

        return View(post);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var post = await Context.JobSeekerPosts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        post.Status = PostStatus.Approved;
        post.UpdatedAt = DateTime.UtcNow;
        await Context.SaveChangesAsync();

        TempData["Success"] = "Post approved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var post = await Context.JobSeekerPosts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        post.Status = PostStatus.Rejected;
        post.UpdatedAt = DateTime.UtcNow;
        await Context.SaveChangesAsync();

        TempData["Success"] = "Post rejected.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var post = await Context.JobSeekerPosts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        var model = new JobSeekerPostFormViewModel
        {
            Id = post.Id,
            JobTitle = post.JobTitle,
            JobCategoryId = post.JobCategoryId,
            Description = post.Description,
            Education = post.Education,
            ExperienceYears = post.ExperienceYears,
            Skills = post.Skills,
            CityId = post.CityId,
            WorkType = post.WorkType,
            ExpectedSalary = post.ExpectedSalary,
            ContactPhone = post.ContactPhone,
            ImageUrl = post.ImageUrl,
            Status = post.Status
        };

        await PopulateFormSelectsAsync(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, JobSeekerPostFormViewModel model)
    {
        var post = await Context.JobSeekerPosts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        await PopulateFormSelectsAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var imageUrl = post.ImageUrl;

        try
        {
            if (model.Image is not null && model.Image.Length > 0)
            {
                imageUrl = await ImageUploadService.SaveImageAsync(model.Image, "job-seekers");
                ImageUploadService.DeleteImage(post.ImageUrl);
            }
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Image), ex.Message);
            return View(model);
        }

        post.JobTitle = model.JobTitle.Trim();
        post.JobCategoryId = model.JobCategoryId;
        post.Description = model.Description.Trim();
        post.Education = model.Education?.Trim();
        post.ExperienceYears = model.ExperienceYears;
        post.Skills = model.Skills?.Trim();
        post.CityId = model.CityId;
        post.WorkType = model.WorkType;
        post.ExpectedSalary = model.ExpectedSalary;
        post.ContactPhone = model.ContactPhone.Trim();
        post.ImageUrl = imageUrl;
        post.Status = model.Status;
        post.UpdatedAt = DateTime.UtcNow;

        await Context.SaveChangesAsync();

        TempData["Success"] = "Post updated.";
        return RedirectToAction(nameof(Details), new { id = post.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var post = await Context.JobSeekerPosts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        ImageUploadService.DeleteImage(post.ImageUrl);
        Context.JobSeekerPosts.Remove(post);
        await Context.SaveChangesAsync();

        TempData["Success"] = "Post deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateFormSelectsAsync(JobSeekerPostFormViewModel model)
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
