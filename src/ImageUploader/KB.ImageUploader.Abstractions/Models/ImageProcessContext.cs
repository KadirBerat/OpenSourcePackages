namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageProcessContext
{
    public required ImageUploadInput Input { get; init; }

    public required ImageUploadRequest Request { get; init; }
}
