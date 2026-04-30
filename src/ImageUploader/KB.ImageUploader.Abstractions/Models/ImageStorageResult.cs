namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageStorageResult
{
    public required string FileName { get; init; }

    public string? RelativePath { get; init; }

    public string? PhysicalPath { get; init; }

    public string? StorageKey { get; init; }

    public string? Base64 { get; init; }

    public bool IsEncrypted { get; init; }

    public string? SecurityKeyId { get; init; }
}
