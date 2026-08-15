using System.ComponentModel.DataAnnotations;
using Dalelk.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Dalelk.Web.Models.ViewModels.EmployeeRequests;

public class EmployeeRequestFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Organization name is required.")]
    [StringLength(150, ErrorMessage = "Organization name cannot exceed 150 characters.")]
    [Display(Name = "Organization Name")]
    public string OrganizationName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Requirements are required.")]
    [StringLength(2000, ErrorMessage = "Requirements cannot exceed 2000 characters.")]
    [DataType(DataType.MultilineText)]
    public string Requirements { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job category is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a job category.")]
    [Display(Name = "Job Category")]
    public int JobCategoryId { get; set; }

    [Required(ErrorMessage = "City is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a city.")]
    [Display(Name = "City")]
    public int CityId { get; set; }

    [Required(ErrorMessage = "Work type is required.")]
    [Display(Name = "Work Type")]
    public WorkType WorkType { get; set; }

    [Range(0, 100000000, ErrorMessage = "Salary must be a positive amount.")]
    public decimal? Salary { get; set; }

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
