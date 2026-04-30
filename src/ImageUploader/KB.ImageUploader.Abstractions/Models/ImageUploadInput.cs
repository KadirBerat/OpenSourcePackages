using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageUploadInput
{
    public required Stream Stream { get; init; }

    public required string FileName { get; init; }

    public string? ContentType { get; init; }

    public ImageInputType InputType { get; init; } = ImageInputType.Stream;

    public long? Length { get; init; }

    public string? Source { get; init; }
}
