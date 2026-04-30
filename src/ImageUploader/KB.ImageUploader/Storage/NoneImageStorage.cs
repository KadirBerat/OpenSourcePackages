using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Internal;

namespace KB.ImageUploader.Storage;

public sealed class NoneImageStorage : IImageStorage
{
    public ImageStorageTarget StorageTarget => ImageStorageTarget.None;

    public Task<ImageStorageResult> SaveAsync(
        ImageStorageContext context,
        CancellationToken cancellationToken = default)
    {
        var extension = ImageFormatMapper.NormalizeExtension(context.Extension) ?? ".img";
        var fileName = Path.HasExtension(context.FileName)
            ? context.FileName
            : context.FileName + extension;

        return Task.FromResult(new ImageStorageResult
        {
            FileName = fileName,
            StorageKey = fileName,
            IsEncrypted = context.IsEncrypted,
            SecurityKeyId = context.SecurityKeyId
        });
    }
}
