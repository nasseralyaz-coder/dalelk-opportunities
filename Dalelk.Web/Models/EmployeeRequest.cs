using Dalelk.Web.Models.Enums;

namespace Dalelk.Web.Models;

public class EmployeeRequest
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public string Title { get; set; } = string.Empty;

    public string OrganizationName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Requirements { get; set; } = string.Empty;

    public int JobCategoryId { get; set; }

    public JobCategory? JobCategory { get; set; }

    public int CityId { get; set; }

    public City? City { get; set; }

    public WorkType WorkType { get; set; }

    public decimal? Salary { get; set; }

    public string ContactPhone { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public PostStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
