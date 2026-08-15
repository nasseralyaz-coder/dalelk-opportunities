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

namespace Dalelk.Web.Controllers;

public class JobSeekersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IImageUploadService _imageUploadService;

    public JobSeekersController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
    {
        _context = context;
        _userManager = userManager;
        _imageUploadService = imageUploadService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(JobSeekersSearchViewModel search)
    {
        var query = _context.JobSeekerPosts
            .Include(p => p.City)
            .Include(p => p.JobCategory)
            .AsNoTracking()
            .Where(p => p.Status == PostStatus.Approved);

        if (search.JobCategoryId.HasValue)
        {
            query = query.Where(p => p.JobCategoryId == search.JobCategoryId.Value);
        }

        if (search.CityId.HasValue)
        {
            query = query.Where(p => p.CityId == search.CityId.Value);
        }

        if (search.WorkType.HasValue)
        {
            query = query.Where(p => p.WorkType == search.WorkType.Value);
        }

        if (search.MaxExperienceYears.HasValue)
        {
            query = query.Where(p => p.ExperienceYears <= search.MaxExperienceYears.Value);
        }

        if (!string.IsNullOrWhiteSpace(search.Keyword))
        {
            var keyword = search.Keyword.Trim();
            query = query.Where(p =>
                p.JobTitle.Contains(keyword)
                || p.Description.Contains(keyword)
                || (p.Skills != null && p.Skills.Contains(keyword)));
        }

        search.Results = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        await PopulateSearchSelectsAsync(search);

        return View(search);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var post = await _context.JobSeekerPosts
            .Include(p => p.City)
            .Include(p => p.JobCategory)
            .Include(p => p.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.Status == PostStatus.Approved);

        if (post is null)
        {
            return NotFound();
        }

        return View(post);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> MyPosts()
    {
        var userId = _userManager.GetUserId(User);

        var posts = await _context.JobSeekerPosts
            .Include(p => p.City)
            .Include(p => p.JobCategory)
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(posts);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new JobSeekerPostFormViewModel();
        await PopulateFormSelectsAsync(model);
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JobSeekerPostFormViewModel model)
    {
        await PopulateFormSelectsAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? imageUrl = null;

        try
        {
            imageUrl = await _imageUploadService.SaveImageAsync(model.Image, "job-seekers");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Image), ex.Message);
            return View(model);
        }

        var post = new JobSeekerPost
        {
            UserId = _userManager.GetUserId(User)!,
            JobTitle = model.JobTitle.Trim(),
            JobCategoryId = model.JobCategoryId,
            Description = model.Description.Trim(),
            Education = model.Education?.Trim(),
            ExperienceYears = model.ExperienceYears,
            Skills = model.Skills?.Trim(),
            CityId = model.CityId,
            WorkType = model.WorkType,
            ExpectedSalary = model.ExpectedSalary,
            ContactPhone = model.ContactPhone.Trim(),
            ImageUrl = imageUrl,
            Status = PostStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.JobSeekerPosts.Add(post);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            _imageUploadService.DeleteImage(imageUrl);
            throw;
        }

        TempData["Success"] = "Your post was submitted and is pending review by the admin.";
        return RedirectToAction(nameof(MyPosts));
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var post = await _context.JobSeekerPosts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        if (!IsOwner(post))
        {
            return Forbid();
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
            ImageUrl = post.ImageUrl
        };

        await PopulateFormSelectsAsync(model);

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, JobSeekerPostFormViewModel model)
    {
        var post = await _context.JobSeekerPosts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        if (!IsOwner(post))
        {
            return Forbid();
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
                imageUrl = await _imageUploadService.SaveImageAsync(model.Image, "job-seekers");
                _imageUploadService.DeleteImage(post.ImageUrl);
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
        post.Status = PostStatus.Pending;
        post.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Your post was updated and will be reviewed by the admin again.";
        return RedirectToAction(nameof(MyPosts));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var post = await _context.JobSeekerPosts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        if (!IsOwner(post))
        {
            return Forbid();
        }

        _imageUploadService.DeleteImage(post.ImageUrl);
        _context.JobSeekerPosts.Remove(post);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Post deleted.";
        return RedirectToAction(nameof(MyPosts));
    }

    private bool IsOwner(JobSeekerPost post)
    {
        return post.UserId == _userManager.GetUserId(User);
    }

    private async Task PopulateFormSelectsAsync(JobSeekerPostFormViewModel model)
    {
        model.JobCategories = await _context.JobCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();

        model.Cities = await _context.Cities
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();
    }

    private async Task PopulateSearchSelectsAsync(JobSeekersSearchViewModel search)
    {
        search.JobCategories = await _context.JobCategories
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
