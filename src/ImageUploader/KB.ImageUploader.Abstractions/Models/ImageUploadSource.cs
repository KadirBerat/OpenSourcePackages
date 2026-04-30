using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageUploadSource
{
    public ImageInputType InputType { get; init; } = ImageInputType.Unknown;

    public Stream? Stream { get; init; }

    public byte[]? Bytes { get; init; }

    public string? Url { get; init; }

    public string? Base64 { get; init; }

    public string? FileName { get; init; }

    public string? ContentType { get; init; }

    public long? Length { get; init; }

    public string? Source { get; init; }
}
