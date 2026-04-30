using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Storage;

public sealed class Base64ImageStorage : IImageStorage
{
    private readonly IImageBase64Converter _converter;

    public Base64ImageStorage(IImageBase64Converter converter)
    {
        _converter = converter;
    }

    public ImageStorageTarget StorageTarget => ImageStorageTarget.Base64;

    public async Task<ImageStorageResult> SaveAsync(
        ImageStorageContext context,
        CancellationToken cancellationToken = default)
    {
        var base64 = await _converter.ToBase64Async(
            context.Bytes,
            context.ContentType,
            includeDataUriPrefix: true,
            cancellationToken);

        return new ImageStorageResult
        {
            FileName = context.FileName,
            Base64 = base64,
            StorageKey = context.FileName,
            IsEncrypted = context.IsEncrypted,
            SecurityKeyId = context.SecurityKeyId
        };
    }
}
