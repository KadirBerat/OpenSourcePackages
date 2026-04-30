using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageCompressionSettings
{
    public bool Enabled { get; init; }

    public int Quality { get; init; } = 80;

    public bool RemoveMetadata { get; init; } = true;

    public ImageOutputFormat OutputFormat { get; init; } = ImageOutputFormat.Webp;
}
