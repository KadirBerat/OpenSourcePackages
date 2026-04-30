namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageSqlValue
{
    public byte[] Content { get; set; } = Array.Empty<byte>();

    public string ContentType { get; set; } = default!;

    public string FileName { get; set; } = default!;

    public string Extension { get; set; } = default!;

    public long SizeInBytes { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public bool IsEncrypted { get; set; }

    public string? SecurityKeyId { get; set; }
}
