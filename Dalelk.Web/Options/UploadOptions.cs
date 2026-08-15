namespace Dalelk.Web.Options;

public class UploadOptions
{
    public const string SectionName = "Uploads";

    public long MaxSizeBytes { get; set; } = 5 * 1024 * 1024;

    public string[] AllowedExtensions { get; set; } = Array.Empty<string>();
}
