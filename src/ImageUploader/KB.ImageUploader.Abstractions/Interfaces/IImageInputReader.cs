using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageInputReader
{
    bool CanRead(ImageInputType inputType);

    Task<ImageUploadInput> ReadAsync(
        ImageUploadSource source,
        CancellationToken cancellationToken = default);
}
