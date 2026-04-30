using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageUploader
{
    Task<ImageUploadResult> UploadAsync(
        ImageUploadInput input,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default);

    Task<ImageUploadResult> UploadFromUrlAsync(
        string url,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default);

    Task<ImageUploadResult> UploadFromBase64Async(
        string base64,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default);
}
