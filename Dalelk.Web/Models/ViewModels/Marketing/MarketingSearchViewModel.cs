using System.ComponentModel.DataAnnotations;
using Dalelk.Web.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Dalelk.Web.Models.ViewModels.Marketing;

public class MarketingSearchViewModel
{
    public string? Keyword { get; set; }

    [Display(Name = "Marketing Category")]
    public int? MarketingCategoryId { get; set; }

    [Display(Name = "City")]
    public int? CityId { get; set; }

    public List<MarketingAd> Results { get; set; } = new();

    public List<SelectListItem> MarketingCategories { get; set; } = new();

    public List<SelectListItem> Cities { get; set; } = new();
}
