using System.Globalization;
using Dalelk.Web.Models.Enums;

namespace Dalelk.Web.Helpers;

public static class UiText
{
    private static readonly CultureInfo ArabicCulture = CultureInfo.GetCultureInfo("ar-YE");

    public static string WorkTypeText(WorkType type) => type switch
    {
        WorkType.FullTime => "دوام كامل",
        WorkType.PartTime => "دوام جزئي",
        WorkType.Contract => "عقد",
        WorkType.Remote => "عن بُعد",
        WorkType.Internship => "تدريب",
        _ => type.ToString()
    };

    public static string PostStatusText(PostStatus status) => status switch
    {
        PostStatus.Pending => "قيد المراجعة",
        PostStatus.Approved => "منشور",
        PostStatus.Rejected => "مرفوض",
        PostStatus.Expired => "منتهي",
        _ => status.ToString()
    };

    public static string PostStatusClass(PostStatus status) => status switch
    {
        PostStatus.Pending => "badge-warning",
        PostStatus.Approved => "badge-success",
        PostStatus.Rejected => "badge-danger",
        PostStatus.Expired => "badge-muted",
        _ => "badge-muted"
    };

    public static string MarketingAdStatusText(MarketingAdStatus status) => status switch
    {
        MarketingAdStatus.Draft => "مسودة",
        MarketingAdStatus.Active => "نشط",
        MarketingAdStatus.Inactive => "متوقف",
        MarketingAdStatus.Expired => "منتهي",
        _ => status.ToString()
    };

    public static string MarketingAdStatusClass(MarketingAdStatus status) => status switch
    {
        MarketingAdStatus.Draft => "badge-muted",
        MarketingAdStatus.Active => "badge-success",
        MarketingAdStatus.Inactive => "badge-danger",
        MarketingAdStatus.Expired => "badge-muted",
        _ => "badge-muted"
    };

    public static string FormatDate(DateTime date) => date.ToString("dd MMMM yyyy", ArabicCulture);

    public static string FormatDateTime(DateTime date) => date.ToString("dd MMMM yyyy", ArabicCulture) + " — " + date.ToString("hh:mm tt", ArabicCulture);

    public static string Shorten(string? value, int maxLength = 130)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var trimmed = value.Trim();
        if (trimmed.Length <= maxLength)
        {
            return trimmed;
        }

        return trimmed.Substring(0, maxLength).TrimEnd() + "…";
    }

    public static string Salary(decimal? amount)
    {
        return amount.HasValue ? $"{amount.Value:N0} ريال" : "غير محدّد";
    }

    public static string Salary(decimal? amount, string currency)
    {
        return amount.HasValue ? $"{amount.Value:N0} {currency}" : "غير محدّد";
    }
}
