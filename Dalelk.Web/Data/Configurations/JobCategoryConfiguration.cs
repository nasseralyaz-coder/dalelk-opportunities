using Dalelk.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dalelk.Web.Data.Configurations;

public class JobCategoryConfiguration : IEntityTypeConfiguration<JobCategory>
{
    public void Configure(EntityTypeBuilder<JobCategory> builder)
    {
        builder.Property(c => c.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.HasMany(c => c.JobSeekerPosts)
            .WithOne(p => p.JobCategory)
            .HasForeignKey(p => p.JobCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.EmployeeRequests)
            .WithOne(r => r.JobCategory)
            .HasForeignKey(r => r.JobCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
