using Microsoft.AspNetCore.Identity;

namespace Dalelk.Web.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<JobSeekerPost> JobSeekerPosts { get; set; } = new List<JobSeekerPost>();

    public ICollection<EmployeeRequest> EmployeeRequests { get; set; } = new List<EmployeeRequest>();
}
