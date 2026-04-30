using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Compression.Behaviors;

public sealed class ImageCompressionPipelineBehavior : IImagePipelineBehavior
{
    private readonly IImageCompressor _compressor;

    public int Order => 100;

    public ImageCompressionPipelineBehavior(IImageCompressor compressor)
    {
        _compressor = compressor;
    }

    public async Task<ImageProcessResult> HandleAsync(
        ImageProcessResult current,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Compression is null || !request.Compression.Enabled)
            return current;

        return await _compressor.CompressAsync(
            current,
            request.Compression,
            cancellationToken);
    }
}
