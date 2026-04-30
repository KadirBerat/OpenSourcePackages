using System.Security.Cryptography;
using KB.ImageUploader.Abstractions.Constants;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Security.Internal;
using KB.ImageUploader.Security.Options;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Security.Services;

public sealed class AesGcmImageEncryptor : IImageEncryptor
{
    private const int NonceSizeInBytes = 12;
    private const int TagSizeInBytes = 16;

    private readonly ImageUploaderSecurityOptions _options;

    public AesGcmImageEncryptor(IOptions<ImageUploaderSecurityOptions> options)
    {
        _options = options.Value;
    }

    public Task<ImageEncryptionResult> EncryptAsync(
        byte[] plainBytes,
        ImageSecurityOptions options,
        CancellationToken cancellationToken = default)
    {
        if (plainBytes.Length == 0)
            throw new ImageProcessingException("Image bytes cannot be empty.");

        var key = SymmetricKeyResolver.ResolveKey(_options.Key);
        var keyId = options.KeyId ?? _options.KeyId;
        var algorithm = _options.Algorithm;

        var nonce = RandomNumberGenerator.GetBytes(NonceSizeInBytes);
        var cipherText = new byte[plainBytes.Length];
        var tag = new byte[TagSizeInBytes];

        using var aes = new AesGcm(key, TagSizeInBytes);
        aes.Encrypt(nonce, plainBytes, cipherText, tag);

        var packageBytes = EncryptedImagePackage.Pack(
            cipherText,
            nonce,
            tag,
            keyId,
            algorithm);

        return Task.FromResult(new ImageEncryptionResult
        {
            Bytes = packageBytes,
            Extension = ImageUploaderDefaults.DefaultEncryptedFileExtension,
            ContentType = ImageContentTypes.OctetStream,
            IsEncrypted = true,
            KeyId = keyId,
            Algorithm = algorithm
        });
    }
}
