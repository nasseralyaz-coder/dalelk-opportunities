using System.ComponentModel.DataAnnotations;

namespace Dalelk.Web.Models.ViewModels.Admin;

public class MarketingCategoryViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
