namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImagePathResult
{
    public required string FileName { get; init; }

    public string? Folder { get; init; }

    public string? RelativePath { get; init; }

    public string? PhysicalPath { get; init; }

    public string? StorageKey { get; init; }
}
