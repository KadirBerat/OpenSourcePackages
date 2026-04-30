using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageStorage
{
    ImageStorageTarget StorageTarget { get; }

    Task<ImageStorageResult> SaveAsync(
        ImageStorageContext context,
        CancellationToken cancellationToken = default);
}
