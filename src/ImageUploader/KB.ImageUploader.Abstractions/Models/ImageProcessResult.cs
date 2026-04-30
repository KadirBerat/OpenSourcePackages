namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageProcessResult
{
    public required byte[] Bytes { get; init; }

    public required string FileName { get; init; }

    public required string Extension { get; init; }

    public required string ContentType { get; init; }

    public long SizeInBytes => Bytes.LongLength;

    public int? Width { get; init; }

    public int? Height { get; init; }

    public bool IsEncrypted { get; init; }

    public string? SecurityKeyId { get; init; }

    public ImageMetadata? Metadata { get; init; }

    public ImageProcessResult WithBytes(
        byte[] bytes,
        string? fileName = null,
        string? extension = null,
        string? contentType = null,
        bool? isEncrypted = null,
        string? securityKeyId = null)
    {
        return new ImageProcessResult
        {
            Bytes = bytes,
            FileName = fileName ?? FileName,
            Extension = extension ?? Extension,
            ContentType = contentType ?? ContentType,
            Width = Width,
            Height = Height,
            Metadata = Metadata,
            IsEncrypted = isEncrypted ?? IsEncrypted,
            SecurityKeyId = securityKeyId ?? SecurityKeyId
        };
    }
}
