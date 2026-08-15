using Dalelk.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dalelk.Web.Data.Configurations;

public class MarketingAdConfiguration : IEntityTypeConfiguration<MarketingAd>
{
    public void Configure(EntityTypeBuilder<MarketingAd> builder)
    {
        builder.Property(a => a.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.Description)
            .HasMaxLength(3000)
            .IsRequired();

        builder.Property(a => a.CompanyName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(a => a.ContactPhone)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.ImageUrl)
            .HasMaxLength(300);

        builder.Property(a => a.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(a => a.Status);

        builder.HasIndex(a => new { a.Status, a.EndDate });

        builder.HasOne(a => a.MarketingCategory)
            .WithMany(c => c.MarketingAds)
            .HasForeignKey(a => a.MarketingCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.City)
            .WithMany(c => c.MarketingAds)
            .HasForeignKey(a => a.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
