using Dalelk.Web.Models;

namespace Dalelk.Web.Models.ViewModels.Admin;

public class AdminUserDetailsViewModel
{
    public string Id { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; }

    public bool IsAdmin { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<JobSeekerPost> JobSeekerPosts { get; set; } = new();

    public List<EmployeeRequest> EmployeeRequests { get; set; } = new();
}
