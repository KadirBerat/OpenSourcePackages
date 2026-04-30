using KB.ImageUploader.Abstractions.Constants;
using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Abstractions.Options;

public sealed class ImageProcessingOptions
{
    public ImageOutputFormat DefaultOutputFormat { get; set; } = ImageOutputFormat.Original;

    public int DefaultJpegQuality { get; set; } = ImageUploaderDefaults.DefaultJpegQuality;

    public int DefaultWebpQuality { get; set; } = ImageUploaderDefaults.DefaultWebpQuality;

    public ImageAnchorPosition DefaultAnchorPosition { get; set; } = ImageAnchorPosition.Center;
}
