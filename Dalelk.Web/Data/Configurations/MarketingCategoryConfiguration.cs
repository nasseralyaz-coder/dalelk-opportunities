using Dalelk.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dalelk.Web.Data.Configurations;

public class MarketingCategoryConfiguration : IEntityTypeConfiguration<MarketingCategory>
{
    public void Configure(EntityTypeBuilder<MarketingCategory> builder)
    {
        builder.Property(c => c.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.HasMany(c => c.MarketingAds)
            .WithOne(a => a.MarketingCategory)
            .HasForeignKey(a => a.MarketingCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
