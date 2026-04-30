using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageCompressor
{
    Task<ImageProcessResult> CompressAsync(
        ImageProcessResult input,
        ImageCompressionOptions options,
        CancellationToken cancellationToken = default);
}
