namespace Dalelk.Web.Models.ViewModels.Admin;

public class AdminUserListItemViewModel
{
    public string Id { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; }

    public bool IsAdmin { get; set; }

    public DateTime CreatedAt { get; set; }

    public int JobSeekerPostsCount { get; set; }

    public int EmployeeRequestsCount { get; set; }
}
