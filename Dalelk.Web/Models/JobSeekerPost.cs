using Dalelk.Web.Models.Enums;

namespace Dalelk.Web.Models;

public class JobSeekerPost
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public string JobTitle { get; set; } = string.Empty;

    public int JobCategoryId { get; set; }

    public JobCategory? JobCategory { get; set; }

    public string Description { get; set; } = string.Empty;

    public string? Education { get; set; }

    public int ExperienceYears { get; set; }

    public string? Skills { get; set; }

    public int CityId { get; set; }

    public City? City { get; set; }

    public WorkType WorkType { get; set; }

    public decimal? ExpectedSalary { get; set; }

    public string ContactPhone { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public PostStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
