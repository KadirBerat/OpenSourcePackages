namespace KB.ImageUploader.Security.Options;

public sealed class ImageUploaderSecurityOptions
{
    /// <summary>
    /// Encryption key. Recommended value: base64 encoded 32-byte key.
    /// Plain text keys are also accepted and are normalized to 32 bytes with SHA256.
    /// </summary>
    public string Key { get; set; } = default!;

    public string KeyId { get; set; } = "default-v1";

    public string Algorithm { get; set; } = "AES-256-GCM";
}
