using Dalelk.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dalelk.Web.Data.Configurations;

public class JobSeekerPostConfiguration : IEntityTypeConfiguration<JobSeekerPost>
{
    public void Configure(EntityTypeBuilder<JobSeekerPost> builder)
    {
        builder.Property(p => p.JobTitle)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(p => p.Education)
            .HasMaxLength(500);

        builder.Property(p => p.Skills)
            .HasMaxLength(1000);

        builder.Property(p => p.ContactPhone)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.ImageUrl)
            .HasMaxLength(300);

        builder.Property(p => p.ExpectedSalary)
            .HasPrecision(18, 2);

        builder.Property(p => p.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(p => p.Status);
    }
}
