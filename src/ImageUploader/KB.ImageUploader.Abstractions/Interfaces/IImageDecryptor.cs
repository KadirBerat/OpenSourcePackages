using KB.ImageUploader.Abstractions.Options;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageDecryptor
{
    Task<byte[]> DecryptAsync(
        byte[] encryptedBytes,
        ImageSecurityOptions options,
        CancellationToken cancellationToken = default);
}
