using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageProcessor
{
    Task<ImageProcessResult> ProcessAsync(
        ImageProcessContext context,
        CancellationToken cancellationToken = default);
}
