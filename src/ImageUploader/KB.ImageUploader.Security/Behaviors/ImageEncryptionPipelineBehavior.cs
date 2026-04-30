using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Security.Behaviors;

public sealed class ImageEncryptionPipelineBehavior : IImagePipelineBehavior
{
    private readonly IImageEncryptor _encryptor;

    public int Order => 200;

    public ImageEncryptionPipelineBehavior(IImageEncryptor encryptor)
    {
        _encryptor = encryptor;
    }

    public async Task<ImageProcessResult> HandleAsync(
        ImageProcessResult current,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Security is null || !request.Security.Enabled)
            return current;

        if (request.Security.Mode != ImageSecurityMode.Encrypt)
            return current;

        var encrypted = await _encryptor.EncryptAsync(
            current.Bytes,
            request.Security,
            cancellationToken);

        return current.WithBytes(
            encrypted.Bytes,
            fileName: Path.ChangeExtension(current.FileName, encrypted.Extension),
            extension: encrypted.Extension,
            contentType: encrypted.ContentType,
            isEncrypted: encrypted.IsEncrypted,
            securityKeyId: encrypted.KeyId);
    }
}
