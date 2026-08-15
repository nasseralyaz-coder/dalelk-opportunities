using Dalelk.Web.Data;
using Dalelk.Web.Models;
using Dalelk.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dalelk.Web.Areas.Admin.Controllers;

public abstract class AdminBaseController : Controller
{
    protected readonly ApplicationDbContext Context;
    protected readonly UserManager<ApplicationUser> UserManager;
    protected readonly IImageUploadService ImageUploadService;

    protected AdminBaseController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IImageUploadService imageUploadService)
    {
        Context = context;
        UserManager = userManager;
        ImageUploadService = imageUploadService;
    }
}
