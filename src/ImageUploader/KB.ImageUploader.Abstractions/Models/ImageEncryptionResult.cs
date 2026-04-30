namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageEncryptionResult
{
    public required byte[] Bytes { get; init; }

    public required string Extension { get; init; }

    public required string ContentType { get; init; }

    public bool IsEncrypted { get; init; } = true;

    public string? KeyId { get; init; }

    public string? Algorithm { get; init; }
}
