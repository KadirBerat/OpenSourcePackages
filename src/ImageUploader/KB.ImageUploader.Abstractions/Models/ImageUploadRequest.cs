using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Options;

namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageUploadRequest
{
    public ImageStorageTarget StorageTarget { get; set; } = ImageStorageTarget.WebRoot;

    public string? Folder { get; set; }

    public string? FileName { get; set; }

    public bool GenerateUniqueFileName { get; set; } = true;

    public bool Overwrite { get; set; } = false;

    public ImageProcessMode ProcessMode { get; set; } = ImageProcessMode.Original;

    public ImageResizeMode ResizeMode { get; set; } = ImageResizeMode.None;

    public ImageAnchorPosition AnchorPosition { get; set; } = ImageAnchorPosition.Center;

    public int? Width { get; set; }

    public int? Height { get; set; }

    public ImageOutputFormat OutputFormat { get; set; } = ImageOutputFormat.Original;

    public ImageCompressionOptions? Compression { get; set; }

    public ImageSecurityOptions? Security { get; set; }

    public bool ReturnBytes { get; set; } = false;
}
