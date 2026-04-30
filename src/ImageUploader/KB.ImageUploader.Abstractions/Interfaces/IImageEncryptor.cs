using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImageEncryptor
{
    Task<ImageEncryptionResult> EncryptAsync(
        byte[] plainBytes,
        ImageSecurityOptions options,
        CancellationToken cancellationToken = default);
}
