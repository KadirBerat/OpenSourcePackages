namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageBinary
{
    public required byte[] Bytes { get; init; }

    public required string FileName { get; init; }

    public required string Extension { get; init; }

    public required string ContentType { get; init; }

    public ImageMetadata? Metadata { get; init; }
}
