using Dalelk.Web.Options;
using Microsoft.Extensions.Options;

namespace Dalelk.Web.Services;

public class ImageUploadService : IImageUploadService
{
    private readonly IWebHostEnvironment _environment;
    private readonly IOptions<UploadOptions> _options;

    public ImageUploadService(IWebHostEnvironment environment, IOptions<UploadOptions> options)
    {
        _environment = environment;
        _options = options;
    }

    public async Task<string?> SaveImageAsync(IFormFile? file, string folder)
    {
        if (file is null || file.Length == 0)
        {
            return null;
        }

        var uploadOptions = _options.Value;
        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrEmpty(extension)
            || !uploadOptions.AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"File type '{extension}' is not allowed.");
        }

        if (file.Length > uploadOptions.MaxSizeBytes)
        {
            throw new InvalidOperationException($"File size exceeds the maximum allowed size of {uploadOptions.MaxSizeBytes / (1024 * 1024)} MB.");
        }

        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only image files are allowed.");
        }

        var webRootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var uploadRoot = Path.Combine(webRootPath, "uploads", folder);
        Directory.CreateDirectory(uploadRoot);

        var safeFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadRoot, safeFileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/{folder}/{safeFileName}";
    }

    public void DeleteImage(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        var webRootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var relative = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);

        if (Path.IsPathRooted(relative))
        {
            return;
        }

        var fullPath = Path.GetFullPath(Path.Combine(webRootPath, relative));
        var webRootFullPath = Path.GetFullPath(webRootPath);

        if (!fullPath.StartsWith(webRootFullPath, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}
