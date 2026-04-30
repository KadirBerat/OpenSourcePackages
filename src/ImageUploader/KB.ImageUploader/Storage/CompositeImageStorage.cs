using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Storage;

public sealed class CompositeImageStorage : IImageStorage
{
    private readonly IReadOnlyDictionary<ImageStorageTarget, IImageStorage> _storages;

    public CompositeImageStorage(IEnumerable<IImageStorage> storages)
    {
        _storages = storages.ToDictionary(x => x.StorageTarget, x => x);
    }

    public ImageStorageTarget StorageTarget => ImageStorageTarget.None;

    public Task<ImageStorageResult> SaveAsync(
        ImageStorageContext context,
        CancellationToken cancellationToken = default)
    {
        if (!_storages.TryGetValue(context.StorageTarget, out var storage))
            throw new ImageStorageException($"No image storage was registered for target '{context.StorageTarget}'.");

        return storage.SaveAsync(context, cancellationToken);
    }
}
