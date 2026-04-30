using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Abstractions.Options;

public sealed class ImageCompressionOptions
{
    public bool Enabled { get; set; } = false;

    public int Quality { get; set; } = 80;

    public bool RemoveMetadata { get; set; } = true;

    public ImageOutputFormat OutputFormat { get; set; } = ImageOutputFormat.Webp;
}
