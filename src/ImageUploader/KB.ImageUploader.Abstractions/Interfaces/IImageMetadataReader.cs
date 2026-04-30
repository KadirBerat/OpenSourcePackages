using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageMetadataReader
{
    Task<ImageMetadata> ReadAsync(
        byte[] bytes,
        string? fileName = null,
        string? contentType = null,
        CancellationToken cancellationToken = default);
}
