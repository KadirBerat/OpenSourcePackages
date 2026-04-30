using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageStorageContext
{
    public required byte[] Bytes { get; init; }

    public required ImageUploadRequest Request { get; init; }

    public required string FileName { get; init; }

    public required string Extension { get; init; }

    public required string ContentType { get; init; }

    public ImageStorageTarget StorageTarget => Request.StorageTarget;

    public bool IsEncrypted { get; init; }

    public string? SecurityKeyId { get; init; }

    public int? Width { get; init; }

    public int? Height { get; init; }
}
