namespace Dalelk.Web.Models;

public class MarketingCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<MarketingAd> MarketingAds { get; set; } = new List<MarketingAd>();
}
