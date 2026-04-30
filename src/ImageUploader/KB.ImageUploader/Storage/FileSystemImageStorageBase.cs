using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Storage;

public abstract class FileSystemImageStorageBase : IImageStorage
{
    private readonly IImagePathGenerator _pathGenerator;
    private readonly ImageUploaderOptions _options;

    protected FileSystemImageStorageBase(
        IImagePathGenerator pathGenerator,
        IOptions<ImageUploaderOptions> options)
    {
        _pathGenerator = pathGenerator;
        _options = options.Value;
    }

    public abstract ImageStorageTarget StorageTarget { get; }

    public async Task<ImageStorageResult> SaveAsync(
        ImageStorageContext context,
        CancellationToken cancellationToken = default)
    {
        var path = _pathGenerator.GeneratePath(context);

        if (string.IsNullOrWhiteSpace(path.PhysicalPath))
            throw new ImageStorageException("Physical path could not be generated.");

        var physicalPath = path.PhysicalPath;
        var relativePath = path.RelativePath;
        var storageKey = path.StorageKey;
        var fileName = path.FileName;

        var directory = Path.GetDirectoryName(physicalPath);
        if (string.IsNullOrWhiteSpace(directory))
            throw new ImageStorageException("Image storage directory could not be determined.");

        if (!Directory.Exists(directory))
        {
            if (!_options.Storage.CreateFolderIfNotExists)
                throw new ImageStorageException($"Image storage directory does not exist: {directory}");

            Directory.CreateDirectory(directory);
        }

        if (File.Exists(physicalPath) && !context.Request.Overwrite)
        {
            var available = GetAvailablePath(physicalPath, relativePath, storageKey);
            physicalPath = available.PhysicalPath;
            relativePath = available.RelativePath;
            storageKey = available.StorageKey;
            fileName = Path.GetFileName(physicalPath);
        }

        await File.WriteAllBytesAsync(physicalPath, context.Bytes, cancellationToken);

        return new ImageStorageResult
        {
            FileName = fileName,
            RelativePath = relativePath,
            PhysicalPath = physicalPath,
            StorageKey = storageKey,
            IsEncrypted = context.IsEncrypted,
            SecurityKeyId = context.SecurityKeyId
        };
    }

    private static AvailablePath GetAvailablePath(string physicalPath, string? relativePath, string? storageKey)
    {
        var directory = Path.GetDirectoryName(physicalPath)!;
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(physicalPath);
        var extension = Path.GetExtension(physicalPath);

        for (var i = 1; i < 10_000; i++)
        {
            var candidateFileName = $"{fileNameWithoutExtension}-{i}{extension}";
            var candidatePhysicalPath = Path.Combine(directory, candidateFileName);

            if (File.Exists(candidatePhysicalPath))
                continue;

            return new AvailablePath(
                candidatePhysicalPath,
                ReplaceFileName(relativePath, candidateFileName),
                ReplaceFileName(storageKey, candidateFileName));
        }

        throw new ImageStorageException("Could not generate an available image file path.");
    }

    private static string? ReplaceFileName(string? path, string newFileName)
    {
        if (string.IsNullOrWhiteSpace(path))
            return path;

        var normalized = path.Replace('\\', '/');
        var lastSlash = normalized.LastIndexOf('/');

        if (lastSlash < 0)
            return newFileName;

        return normalized[..(lastSlash + 1)] + newFileName;
    }

    private sealed record AvailablePath(string PhysicalPath, string? RelativePath, string? StorageKey);
}
