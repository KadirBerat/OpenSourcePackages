using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.InputReaders;

public sealed class Base64ImageInputReader : IImageInputReader
{
    private readonly IImageBase64Converter _converter;

    public Base64ImageInputReader(IImageBase64Converter converter)
    {
        _converter = converter;
    }

    public bool CanRead(ImageInputType inputType) => inputType == ImageInputType.Base64;

    public async Task<ImageUploadInput> ReadAsync(
        ImageUploadSource source,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(source.Base64))
            throw new ImageUploadException("Base64 image content is required.");

        var image = await _converter.FromBase64Async(
            source.Base64,
            source.FileName,
            cancellationToken);

        return new ImageUploadInput
        {
            Stream = new MemoryStream(image.Bytes),
            FileName = image.FileName,
            ContentType = image.ContentType,
            Length = image.Bytes.LongLength,
            InputType = ImageInputType.Base64,
            Source = source.Source
        };
    }
}
