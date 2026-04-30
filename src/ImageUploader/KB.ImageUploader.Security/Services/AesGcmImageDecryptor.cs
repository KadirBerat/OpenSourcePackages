using System.Security.Cryptography;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Security.Internal;
using KB.ImageUploader.Security.Options;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Security.Services;

public sealed class AesGcmImageDecryptor : IImageDecryptor
{
    private const int TagSizeInBytes = 16;

    private readonly ImageUploaderSecurityOptions _options;

    public AesGcmImageDecryptor(IOptions<ImageUploaderSecurityOptions> options)
    {
        _options = options.Value;
    }

    public Task<byte[]> DecryptAsync(
        byte[] encryptedBytes,
        ImageSecurityOptions options,
        CancellationToken cancellationToken = default)
    {
        if (encryptedBytes.Length == 0)
            throw new ImageProcessingException("Encrypted image bytes cannot be empty.");

        var package = EncryptedImagePackage.Unpack(encryptedBytes);
        var key = SymmetricKeyResolver.ResolveKey(_options.Key);
        var plainBytes = new byte[package.CipherText.Length];

        using var aes = new AesGcm(key, TagSizeInBytes);
        aes.Decrypt(package.Nonce, package.CipherText, package.Tag, plainBytes);

        return Task.FromResult(plainBytes);
    }
}
