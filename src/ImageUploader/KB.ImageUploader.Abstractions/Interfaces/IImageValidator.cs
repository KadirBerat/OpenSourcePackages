using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageValidator
{
    Task<ImageValidationResult> ValidateAsync(
        ImageUploadInput input,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default);
}
