namespace Dalelk.Web.Services;

public interface IImageUploadService
{
    Task<string?> SaveImageAsync(IFormFile? file, string folder);

    void DeleteImage(string? relativePath);
}
