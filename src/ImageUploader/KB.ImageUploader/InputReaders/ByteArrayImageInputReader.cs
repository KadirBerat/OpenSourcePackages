using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Internal;

namespace KB.ImageUploader.InputReaders;

public sealed class ByteArrayImageInputReader : IImageInputReader
{
    public bool CanRead(ImageInputType inputType) => inputType == ImageInputType.ByteArray;

    public Task<ImageUploadInput> ReadAsync(
        ImageUploadSource source,
        CancellationToken cancellationToken = default)
    {
        if (source.Bytes is null || source.Bytes.Length == 0)
            throw new ImageUploadException("Image byte array is required.");

        var contentType = source.ContentType ?? ImageFormatMapper.DetectContentTypeFromMagicBytes(source.Bytes);
        var extension = Path.GetExtension(source.FileName);

        if (string.IsNullOrWhiteSpace(extension))
            extension = ImageFormatMapper.GetExtensionFromContentType(contentType) ?? ".img";

        var fileName = source.FileName ?? $"image-{Guid.NewGuid():N}{extension}";

        return Task.FromResult(new ImageUploadInput
        {
            Stream = new MemoryStream(source.Bytes),
            FileName = fileName,
            ContentType = contentType,
            Length = source.Bytes.LongLength,
            InputType = ImageInputType.ByteArray,
            Source = source.Source
        });
    }
}
