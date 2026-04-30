using KB.ImageUploader.Abstractions.Constants;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Internal;

namespace KB.ImageUploader.Base64;

public sealed class DefaultImageBase64Converter : IImageBase64Converter
{
    public Task<string> ToBase64Async(
        byte[] bytes,
        string contentType,
        bool includeDataUriPrefix = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bytes);

        cancellationToken.ThrowIfCancellationRequested();

        var base64 = Convert.ToBase64String(bytes);

        if (!includeDataUriPrefix)
            return Task.FromResult(base64);

        var finalContentType = string.IsNullOrWhiteSpace(contentType)
            ? ImageContentTypes.OctetStream
            : contentType;

        return Task.FromResult($"data:{finalContentType};base64,{base64}");
    }

    public Task<ImageBinary> FromBase64Async(
        string base64,
        string? fileName = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(base64))
            throw new ArgumentException("Base64 value cannot be empty.", nameof(base64));

        cancellationToken.ThrowIfCancellationRequested();

        var contentType = ImageContentTypes.OctetStream;
        var payload = base64.Trim();

        if (payload.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            var commaIndex = payload.IndexOf(',', StringComparison.Ordinal);
            if (commaIndex < 0)
                throw new FormatException("Base64 data URI is not valid.");

            var metadata = payload[..commaIndex];
            payload = payload[(commaIndex + 1)..];

            var mediaTypeStart = "data:".Length;
            var mediaTypeEnd = metadata.IndexOf(";base64", StringComparison.OrdinalIgnoreCase);

            if (mediaTypeEnd > mediaTypeStart)
                contentType = metadata[mediaTypeStart..mediaTypeEnd];
        }

        var bytes = Convert.FromBase64String(payload);

        if (contentType == ImageContentTypes.OctetStream)
            contentType = ImageFormatMapper.DetectContentTypeFromMagicBytes(bytes) ?? ImageContentTypes.OctetStream;

        var extension = ImageFormatMapper.GetExtensionFromContentType(contentType) ?? ".img";
        var finalFileName = string.IsNullOrWhiteSpace(fileName)
            ? $"base64-image-{Guid.NewGuid():N}{extension}"
            : fileName;

        if (string.IsNullOrWhiteSpace(Path.GetExtension(finalFileName)))
            finalFileName += extension;

        return Task.FromResult(new ImageBinary
        {
            Bytes = bytes,
            FileName = finalFileName,
            Extension = extension,
            ContentType = contentType
        });
    }
}
