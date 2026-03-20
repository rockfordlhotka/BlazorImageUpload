using Microsoft.AspNetCore.Components.Forms;

namespace BlazorImageUpload.Services;

public class ImageService
{
    private readonly string _imagesPath;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

    public ImageService(IWebHostEnvironment env)
    {
        _imagesPath = Path.Combine(env.WebRootPath, "images");
        Directory.CreateDirectory(_imagesPath);
    }

    public IReadOnlyList<string> GetImages()
    {
        return Directory.GetFiles(_imagesPath)
            .Where(f => AllowedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .Select(Path.GetFileName)
            .OfType<string>()
            .OrderByDescending(f => new FileInfo(Path.Combine(_imagesPath, f)).CreationTime)
            .ToList();
    }

    public async Task<string> SaveImageAsync(IBrowserFile file)
    {
        var ext = Path.GetExtension(file.Name).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException($"File type '{ext}' is not allowed. Accepted: jpg, jpeg, png, gif, webp.");

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(_imagesPath, fileName);

        await using var stream = file.OpenReadStream(MaxFileSize);
        await using var fileStream = File.Create(filePath);
        await stream.CopyToAsync(fileStream);

        return fileName;
    }

    public bool DeleteImage(string fileName)
    {
        var filePath = Path.Combine(_imagesPath, Path.GetFileName(fileName));
        if (!File.Exists(filePath)) return false;
        File.Delete(filePath);
        return true;
    }
}
