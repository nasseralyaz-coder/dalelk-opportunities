using Dalelk.Web.Models;

namespace Dalelk.Web.Models.ViewModels;

public class HomeViewModel
{
    public List<JobSeekerPost> LatestJobSeekerPosts { get; set; } = new();

    public List<EmployeeRequest> LatestEmployeeRequests { get; set; } = new();

    public List<MarketingAd> LatestMarketingAds { get; set; } = new();
}
