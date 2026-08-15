namespace Dalelk.Web.Models;

public class City
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<JobSeekerPost> JobSeekerPosts { get; set; } = new List<JobSeekerPost>();

    public ICollection<EmployeeRequest> EmployeeRequests { get; set; } = new List<EmployeeRequest>();

    public ICollection<MarketingAd> MarketingAds { get; set; } = new List<MarketingAd>();
}
