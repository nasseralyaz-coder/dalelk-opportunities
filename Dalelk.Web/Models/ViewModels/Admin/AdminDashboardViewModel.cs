namespace Dalelk.Web.Models.ViewModels.Admin;

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }

    public int TotalJobSeekerPosts { get; set; }

    public int PendingJobSeekerPosts { get; set; }

    public int TotalEmployeeRequests { get; set; }

    public int PendingEmployeeRequests { get; set; }

    public int TotalMarketingAds { get; set; }

    public int ActiveMarketingAds { get; set; }

    public int TotalJobCategories { get; set; }

    public int TotalMarketingCategories { get; set; }

    public int TotalCities { get; set; }
}
