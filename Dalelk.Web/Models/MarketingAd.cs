using Dalelk.Web.Models.Enums;

namespace Dalelk.Web.Models;

public class MarketingAd
{
    public int Id { get; set; }

    public int MarketingCategoryId { get; set; }

    public MarketingCategory? MarketingCategory { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string CompanyName { get; set; } = string.Empty;

    public int CityId { get; set; }

    public City? City { get; set; }

    public string ContactPhone { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public MarketingAdStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
