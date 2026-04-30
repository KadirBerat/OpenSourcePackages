using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageSecuritySettings
{
    public bool Enabled { get; init; }

    public ImageSecurityMode Mode { get; init; } = ImageSecurityMode.None;

    public string? KeyId { get; init; }
}
