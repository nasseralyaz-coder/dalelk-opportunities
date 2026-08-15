using System.ComponentModel.DataAnnotations;
using Dalelk.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Dalelk.Web.Models.ViewModels.Marketing;

public class MarketingAdFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Marketing category is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a marketing category.")]
    [Display(Name = "Marketing Category")]
    public int MarketingCategoryId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(3000, ErrorMessage = "Description cannot exceed 3000 characters.")]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Company name is required.")]
    [StringLength(150, ErrorMessage = "Company name cannot exceed 150 characters.")]
    [Display(Name = "Company Name")]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a city.")]
    [Display(Name = "City")]
    public int CityId { get; set; }

    [Required(ErrorMessage = "Contact phone is required.")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
    [Display(Name = "Contact Phone")]
    public string ContactPhone { get; set; } = string.Empty;

    [Display(Name = "Image")]
    public IFormFile? Image { get; set; }

    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [Display(Name = "Status")]
    public MarketingAdStatus Status { get; set; }

    public List<SelectListItem> MarketingCategories { get; set; } = new();

    public List<SelectListItem> Cities { get; set; } = new();
}
