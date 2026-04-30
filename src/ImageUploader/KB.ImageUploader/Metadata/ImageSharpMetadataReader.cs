using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Internal;
using SixLabors.ImageSharp;

namespace KB.ImageUploader.Metadata;

public sealed class ImageSharpMetadataReader : IImageMetadataReader
{
    public async Task<ImageMetadata> ReadAsync(
        byte[] bytes,
        string? fileName = null,
        string? contentType = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bytes);

        await using var stream = new MemoryStream(bytes);
        var info = await Image.IdentifyAsync(stream, cancellationToken);

        var extension = ImageFormatMapper.NormalizeExtension(Path.GetExtension(fileName));
        var finalContentType = contentType
                               ?? ImageFormatMapper.GetContentTypeFromExtension(extension)
                               ?? ImageFormatMapper.DetectContentTypeFromMagicBytes(bytes);

        return new ImageMetadata
        {
            FileName = fileName,
            Extension = extension,
            ContentType = finalContentType,
            SizeInBytes = bytes.LongLength,
            Width = info?.Width,
            Height = info?.Height,
            FormatName = info?.Metadata.DecodedImageFormat?.Name
        };
    }
}
