using Dalelk.Web.Models;
using Dalelk.Web.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Dalelk.Web.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, SeedOptions seedOptions)
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();

        if (!await dbContext.Database.CanConnectAsync())
        {
            return;
        }

        await SeedRolesAsync(services);
        await SeedLookupDataAsync(dbContext);
        await SeedAdminAsync(services, dbContext, seedOptions);
    }

    private static async Task SeedRolesAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var roleNames = new[] { "User", "Admin" };

        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }

    private static async Task SeedLookupDataAsync(ApplicationDbContext dbContext)
    {
        if (!await dbContext.JobCategories.AnyAsync())
        {
            var jobCategories = new[]
            {
                "تطوير البرمجيات", "التسويق والمبيعات", "المحاسبة والمالية", "الهندسة",
                "خدمة العملاء", "التعليم والتدريب", "الرعاية الصحية", "الإدارة والأعمال",
                "التصميم", "أخرى"
            };

            dbContext.JobCategories.AddRange(jobCategories.Select(name => new JobCategory { Name = name, IsActive = true }));
        }

        if (!await dbContext.MarketingCategories.AnyAsync())
        {
            var marketingCategories = new[] { "منتجات", "شركات", "خدمات", "أخرى" };

            dbContext.MarketingCategories.AddRange(marketingCategories.Select(name => new MarketingCategory { Name = name, IsActive = true }));
        }

        if (!await dbContext.Cities.AnyAsync())
        {
            var cities = new[]
            {
                "صنعاء", "عدن", "تعز", "الحديدة", "إب", "ذمار", "المكلا", "سيئون",
                "صعدة", "حجة", "المحويت", "عمران", "البيضاء", "الضالع", "لحج",
                "أبين", "شبوة", "مأرب", "الجوف", "ريمة", "سقطرى"
            };

            dbContext.Cities.AddRange(cities.Select(name => new City { Name = name, IsActive = true }));
        }

        await dbContext.SaveChangesAsync();
    }

    private static async Task SeedAdminAsync(IServiceProvider services, ApplicationDbContext dbContext, SeedOptions seedOptions)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        var existingAdmins = await userManager.GetUsersInRoleAsync("Admin");
        if (existingAdmins.Count > 0)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(seedOptions.AdminEmail))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(seedOptions.AdminPassword))
        {
            throw new InvalidOperationException(
                "SeedOptions:AdminPassword must be configured to create the admin account. " +
                "Set it in appsettings.json, user-secrets, or environment variables.");
        }

        var admin = new ApplicationUser
        {
            UserName = seedOptions.AdminEmail.Trim(),
            Email = seedOptions.AdminEmail.Trim(),
            FullName = string.IsNullOrWhiteSpace(seedOptions.AdminFullName)
                ? "Platform Administrator"
                : seedOptions.AdminFullName.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(seedOptions.AdminPhoneNumber) ? null : seedOptions.AdminPhoneNumber.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(admin, seedOptions.AdminPassword);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to create the admin account: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
        }

        await userManager.AddToRoleAsync(admin, "Admin");
    }
}
