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
public class UsersController : AdminBaseController
{
    public UsersController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
        : base(context, userManager, imageUploadService)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? keyword = null)
    {
        var query = Context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var searchTerm = keyword.Trim();
            query = query.Where(u =>
                u.FullName.Contains(searchTerm)
                || (u.UserName != null && u.UserName.Contains(searchTerm))
                || (u.Email != null && u.Email.Contains(searchTerm)));
        }

        var users = await query
            .OrderBy(u => u.FullName)
            .ToListAsync();

        var items = new List<AdminUserListItemViewModel>();

        foreach (var user in users)
        {
            var roles = await UserManager.GetRolesAsync(user);

            items.Add(new AdminUserListItemViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                IsActive = user.IsActive,
                IsAdmin = roles.Contains("Admin"),
                CreatedAt = user.CreatedAt,
                JobSeekerPostsCount = await Context.JobSeekerPosts.CountAsync(p => p.UserId == user.Id),
                EmployeeRequestsCount = await Context.EmployeeRequests.CountAsync(r => r.UserId == user.Id)
            });
        }

        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        var user = await UserManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var roles = await UserManager.GetRolesAsync(user);

        var posts = await Context.JobSeekerPosts
            .Include(p => p.City)
            .Include(p => p.JobCategory)
            .AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var requests = await Context.EmployeeRequests
            .Include(r => r.City)
            .Include(r => r.JobCategory)
            .AsNoTracking()
            .Where(r => r.UserId == user.Id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var model = new AdminUserDetailsViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            IsAdmin = roles.Contains("Admin"),
            CreatedAt = user.CreatedAt,
            JobSeekerPosts = posts,
            EmployeeRequests = requests
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(string id)
    {
        var user = await UserManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        user.IsActive = true;
        await UserManager.UpdateAsync(user);

        TempData["Success"] = "User activated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(string id)
    {
        var user = await UserManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (user.Id == UserManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Index));
        }

        if (await UserManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Error"] = "The admin account cannot be deactivated.";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = false;
        await UserManager.UpdateAsync(user);

        TempData["Success"] = "User deactivated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await UserManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (user.Id == UserManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }

        if (await UserManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Error"] = "The admin account cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        var hasContent = await Context.JobSeekerPosts.AnyAsync(p => p.UserId == user.Id)
            || await Context.EmployeeRequests.AnyAsync(r => r.UserId == user.Id);

        if (hasContent)
        {
            TempData["Error"] = "This user has posts or requests. Deactivate the account instead of deleting it.";
            return RedirectToAction(nameof(Index));
        }

        await UserManager.DeleteAsync(user);

        TempData["Success"] = "User deleted.";
        return RedirectToAction(nameof(Index));
    }
}
