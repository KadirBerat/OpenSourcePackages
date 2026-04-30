namespace KB.ImageUploader.Abstractions.Options;

public sealed class ImageUploaderOptions
{
    public ImageValidationOptions Validation { get; set; } = new();

    public ImageStorageOptions Storage { get; set; } = new();

    public ImageProcessingOptions Processing { get; set; } = new();

    public ImageCompressionOptions Compression { get; set; } = new();

    public ImageSecurityOptions Security { get; set; } = new();
}
