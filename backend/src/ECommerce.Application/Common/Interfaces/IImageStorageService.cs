namespace ECommerce.Application.Common.Interfaces;

public interface IImageStorageService
{
    Task<ImageUploadResult> UploadAsync(
        Stream fileStream,
        string originalFileName,
        string contentType,
        string moduleName,
        CancellationToken cancellationToken);

    void Delete(string? imageUrl);
}

public sealed record ImageUploadResult(string ImageUrl, string FileName, long FileSize, string ContentType);
