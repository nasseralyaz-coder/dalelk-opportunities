namespace Dalelk.Web.Options;

public class SeedOptions
{
    public const string SectionName = "Seed";

    public string AdminEmail { get; set; } = string.Empty;

    public string AdminPassword { get; set; } = string.Empty;

    public string AdminFullName { get; set; } = "Platform Administrator";

    public string AdminPhoneNumber { get; set; } = string.Empty;
}
