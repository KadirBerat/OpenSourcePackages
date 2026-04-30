using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageBase64Converter
{
    Task<string> ToBase64Async(
        byte[] bytes,
        string contentType,
        bool includeDataUriPrefix = true,
        CancellationToken cancellationToken = default);

    Task<ImageBinary> FromBase64Async(
        string base64,
        string? fileName = null,
        CancellationToken cancellationToken = default);
}
