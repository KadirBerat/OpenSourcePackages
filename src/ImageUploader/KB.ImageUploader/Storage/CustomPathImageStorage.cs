using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Options;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Storage;

public sealed class CustomPathImageStorage : FileSystemImageStorageBase
{
    public CustomPathImageStorage(IImagePathGenerator pathGenerator, IOptions<ImageUploaderOptions> options)
        : base(pathGenerator, options)
    {
    }

    public override ImageStorageTarget StorageTarget => ImageStorageTarget.CustomPath;
}
