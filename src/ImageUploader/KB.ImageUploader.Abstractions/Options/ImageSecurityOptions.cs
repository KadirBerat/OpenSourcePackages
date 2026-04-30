using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Abstractions.Options;

public sealed class ImageSecurityOptions
{
    public bool Enabled { get; set; } = false;

    public ImageSecurityMode Mode { get; set; } = ImageSecurityMode.None;

    public string? KeyId { get; set; }
}
