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

namespace Dalelk.Web.Controllers;

public class EmployeeRequestsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IImageUploadService _imageUploadService;

    public EmployeeRequestsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
    {
        _context = context;
        _userManager = userManager;
        _imageUploadService = imageUploadService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(EmployeeRequestsSearchViewModel search)
    {
        var query = _context.EmployeeRequests
            .Include(r => r.City)
            .Include(r => r.JobCategory)
            .AsNoTracking()
            .Where(r => r.Status == PostStatus.Approved);

        if (search.JobCategoryId.HasValue)
        {
            query = query.Where(r => r.JobCategoryId == search.JobCategoryId.Value);
        }

        if (search.CityId.HasValue)
        {
            query = query.Where(r => r.CityId == search.CityId.Value);
        }

        if (search.WorkType.HasValue)
        {
            query = query.Where(r => r.WorkType == search.WorkType.Value);
        }

        if (!string.IsNullOrWhiteSpace(search.Keyword))
        {
            var keyword = search.Keyword.Trim();
            query = query.Where(r =>
                r.Title.Contains(keyword)
                || r.OrganizationName.Contains(keyword)
                || r.Description.Contains(keyword)
                || r.Requirements.Contains(keyword));
        }

        search.Results = await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        await PopulateSearchSelectsAsync(search);

        return View(search);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var request = await _context.EmployeeRequests
            .Include(r => r.City)
            .Include(r => r.JobCategory)
            .Include(r => r.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.Status == PostStatus.Approved);

        if (request is null)
        {
            return NotFound();
        }

        return View(request);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> MyRequests()
    {
        var userId = _userManager.GetUserId(User);

        var requests = await _context.EmployeeRequests
            .Include(r => r.City)
            .Include(r => r.JobCategory)
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(requests);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new EmployeeRequestFormViewModel();
        await PopulateFormSelectsAsync(model);
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeRequestFormViewModel model)
    {
        await PopulateFormSelectsAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? imageUrl = null;

        try
        {
            imageUrl = await _imageUploadService.SaveImageAsync(model.Image, "employee-requests");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Image), ex.Message);
            return View(model);
        }

        var request = new EmployeeRequest
        {
            UserId = _userManager.GetUserId(User)!,
            Title = model.Title.Trim(),
            OrganizationName = model.OrganizationName.Trim(),
            Description = model.Description.Trim(),
            Requirements = model.Requirements.Trim(),
            JobCategoryId = model.JobCategoryId,
            CityId = model.CityId,
            WorkType = model.WorkType,
            Salary = model.Salary,
            ContactPhone = model.ContactPhone.Trim(),
            ImageUrl = imageUrl,
            Status = PostStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.EmployeeRequests.Add(request);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            _imageUploadService.DeleteImage(imageUrl);
            throw;
        }

        TempData["Success"] = "Your request was submitted and is pending review by the admin.";
        return RedirectToAction(nameof(MyRequests));
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var request = await _context.EmployeeRequests.FindAsync(id);
        if (request is null)
        {
            return NotFound();
        }

        if (!IsOwner(request))
        {
            return Forbid();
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
            ImageUrl = request.ImageUrl
        };

        await PopulateFormSelectsAsync(model);

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmployeeRequestFormViewModel model)
    {
        var request = await _context.EmployeeRequests.FindAsync(id);
        if (request is null)
        {
            return NotFound();
        }

        if (!IsOwner(request))
        {
            return Forbid();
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
                imageUrl = await _imageUploadService.SaveImageAsync(model.Image, "employee-requests");
                _imageUploadService.DeleteImage(request.ImageUrl);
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
        request.Status = PostStatus.Pending;
        request.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Your request was updated and will be reviewed by the admin again.";
        return RedirectToAction(nameof(MyRequests));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var request = await _context.EmployeeRequests.FindAsync(id);
        if (request is null)
        {
            return NotFound();
        }

        if (!IsOwner(request))
        {
            return Forbid();
        }

        _imageUploadService.DeleteImage(request.ImageUrl);
        _context.EmployeeRequests.Remove(request);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Request deleted.";
        return RedirectToAction(nameof(MyRequests));
    }

    private bool IsOwner(EmployeeRequest request)
    {
        return request.UserId == _userManager.GetUserId(User);
    }

    private async Task PopulateFormSelectsAsync(EmployeeRequestFormViewModel model)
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

    private async Task PopulateSearchSelectsAsync(EmployeeRequestsSearchViewModel search)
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
