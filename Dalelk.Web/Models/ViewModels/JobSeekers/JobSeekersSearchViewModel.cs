using System.ComponentModel.DataAnnotations;
using Dalelk.Web.Models;
using Dalelk.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Dalelk.Web.Models.ViewModels.JobSeekers;

public class JobSeekersSearchViewModel
{
    public string? Keyword { get; set; }

    [Display(Name = "Job Category")]
    public int? JobCategoryId { get; set; }

    [Display(Name = "City")]
    public int? CityId { get; set; }

    [Display(Name = "Work Type")]
    public WorkType? WorkType { get; set; }

    [Range(0, 60)]
    [Display(Name = "Max Experience (Years)")]
    public int? MaxExperienceYears { get; set; }

    public List<JobSeekerPost> Results { get; set; } = new();

    public List<SelectListItem> JobCategories { get; set; } = new();

    public List<SelectListItem> Cities { get; set; } = new();
}
