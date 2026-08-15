using Dalelk.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dalelk.Web.Data.Configurations;

public class EmployeeRequestConfiguration : IEntityTypeConfiguration<EmployeeRequest>
{
    public void Configure(EntityTypeBuilder<EmployeeRequest> builder)
    {
        builder.Property(r => r.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.OrganizationName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(r => r.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(r => r.Requirements)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(r => r.ContactPhone)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(r => r.ImageUrl)
            .HasMaxLength(300);

        builder.Property(r => r.Salary)
            .HasPrecision(18, 2);

        builder.Property(r => r.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(r => r.Status);
    }
}
