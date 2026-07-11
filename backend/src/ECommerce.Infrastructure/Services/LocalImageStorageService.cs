using ECommerce.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace ECommerce.Infrastructure.Services;

/// <summary>
/// Writes uploaded images to <c>wwwroot/uploads/&lt;moduleName&gt;/</c> on local disk and returns a
/// relative URL. Adequate for local/dev and single-instance deployments — a production multi-instance
/// deployment would swap this for a blob-storage-backed implementation behind the same interface.
/// </summary>
public sealed class LocalImageStorageService : IImageStorageService
{
    private readonly IWebHostEnvironment _environment;

    public LocalImageStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<ImageUploadResult> UploadAsync(
        Stream fileStream,
        string originalFileName,
        string contentType,
        string moduleName,
        CancellationToken cancellationToken)
    {
        var webRootPath = _environment.WebRootPath;
        if (string.IsNullOrEmpty(webRootPath))
        {
            webRootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");
        }

        var uploadsDirectory = Path.Combine(webRootPath, "uploads", moduleName);
        Directory.CreateDirectory(uploadsDirectory);

        var extension = Path.GetExtension(originalFileName);
        var fileName = $"{Ulid.NewUlid()}{extension}";
        var filePath = Path.Combine(uploadsDirectory, fileName);

        await using (var destination = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        {
            await fileStream.CopyToAsync(destination, cancellationToken);
        }

        var fileSize = new FileInfo(filePath).Length;
        var imageUrl = $"/uploads/{moduleName}/{fileName}";

        return new ImageUploadResult(imageUrl, fileName, fileSize, contentType);
    }

    public void Delete(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return;
        }

        var webRootPath = _environment.WebRootPath;
        if (string.IsNullOrEmpty(webRootPath))
        {
            webRootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");
        }

        var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var filePath = Path.Combine(webRootPath, relativePath);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
