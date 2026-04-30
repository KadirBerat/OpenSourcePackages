using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.InputReaders;

public sealed class StreamImageInputReader : IImageInputReader
{
    public bool CanRead(ImageInputType inputType) => inputType == ImageInputType.Stream;

    public Task<ImageUploadInput> ReadAsync(
        ImageUploadSource source,
        CancellationToken cancellationToken = default)
    {
        if (source.Stream is null)
            throw new ImageUploadException("Image stream is required.");

        return Task.FromResult(new ImageUploadInput
        {
            Stream = source.Stream,
            FileName = source.FileName ?? $"image-{Guid.NewGuid():N}.img",
            ContentType = source.ContentType,
            Length = source.Length,
            InputType = ImageInputType.Stream,
            Source = source.Source
        });
    }
}
