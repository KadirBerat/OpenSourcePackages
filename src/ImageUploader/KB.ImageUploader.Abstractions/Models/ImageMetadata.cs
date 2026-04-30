namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageMetadata
{
    public string? FileName { get; init; }

    public string? Extension { get; init; }

    public string? ContentType { get; init; }

    public long SizeInBytes { get; init; }

    public int? Width { get; init; }

    public int? Height { get; init; }

    public bool HasAlpha { get; init; }

    public string? FormatName { get; init; }
}
