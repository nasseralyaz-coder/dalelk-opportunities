using System.ComponentModel.DataAnnotations;
using Dalelk.Web.Models;
using Dalelk.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Dalelk.Web.Models.ViewModels.JobSeekers;

public class JobSeekerPostFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Job title is required.")]
    [StringLength(150, ErrorMessage = "Job title cannot exceed 150 characters.")]
    [Display(Name = "Job Title")]
    public string JobTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job category is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a job category.")]
    [Display(Name = "Job Category")]
    public int JobCategoryId { get; set; }

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Education cannot exceed 500 characters.")]
    public string? Education { get; set; }

    [Range(0, 60, ErrorMessage = "Experience must be between 0 and 60 years.")]
    [Display(Name = "Years of Experience")]
    public int ExperienceYears { get; set; }

    [StringLength(1000, ErrorMessage = "Skills cannot exceed 1000 characters.")]
    public string? Skills { get; set; }

    [Required(ErrorMessage = "City is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a city.")]
    [Display(Name = "City")]
    public int CityId { get; set; }

    [Required(ErrorMessage = "Work type is required.")]
    [Display(Name = "Work Type")]
    public WorkType WorkType { get; set; }

    [Range(0, 100000000, ErrorMessage = "Expected salary must be a positive amount.")]
    [Display(Name = "Expected Salary")]
    public decimal? ExpectedSalary { get; set; }

    [Required(ErrorMessage = "Contact phone is required.")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
    [Display(Name = "Contact Phone")]
    public string ContactPhone { get; set; } = string.Empty;

    [Display(Name = "Image")]
    public IFormFile? Image { get; set; }

    public string? ImageUrl { get; set; }

    [Display(Name = "Status")]
    public PostStatus Status { get; set; }

    public List<SelectListItem> JobCategories { get; set; } = new();

    public List<SelectListItem> Cities { get; set; } = new();
}
