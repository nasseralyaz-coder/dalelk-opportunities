using Dalelk.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dalelk.Web.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<JobCategory> JobCategories => Set<JobCategory>();

    public DbSet<City> Cities => Set<City>();

    public DbSet<JobSeekerPost> JobSeekerPosts => Set<JobSeekerPost>();

    public DbSet<EmployeeRequest> EmployeeRequests => Set<EmployeeRequest>();

    public DbSet<MarketingCategory> MarketingCategories => Set<MarketingCategory>();

    public DbSet<MarketingAd> MarketingAds => Set<MarketingAd>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
