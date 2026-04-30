using System.Security.Cryptography;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Security.Options;
using KB.ImageUploader.Security.Services;

namespace KB.ImageUploader.Security.Tests;

public sealed class AesGcmImageEncryptionTests
{
    private static readonly string Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    [Fact]
    public async Task EncryptAsync_AndDecryptAsync_RoundTripBytes()
    {
        var securityOptions = Microsoft.Extensions.Options.Options.Create(new ImageUploaderSecurityOptions
        {
            Key = Key,
            KeyId = "test-key"
        });

        var encryptor = new AesGcmImageEncryptor(securityOptions);
        var decryptor = new AesGcmImageDecryptor(securityOptions);

        var encrypted = await encryptor.EncryptAsync(
            TestImageData.ValidPng,
            new ImageSecurityOptions { Enabled = true });

        var decrypted = await decryptor.DecryptAsync(
            encrypted.Bytes,
            new ImageSecurityOptions { Enabled = true });

        Assert.True(encrypted.IsEncrypted);
        Assert.Equal("test-key", encrypted.KeyId);
        Assert.NotEqual(TestImageData.ValidPng, encrypted.Bytes);
        Assert.Equal(TestImageData.ValidPng, decrypted);
    }

    [Fact]
    public async Task EncryptAsync_Throws_WhenBytesAreEmpty()
    {
        var encryptor = new AesGcmImageEncryptor(Microsoft.Extensions.Options.Options.Create(new ImageUploaderSecurityOptions
        {
            Key = Key
        }));

        await Assert.ThrowsAsync<ImageProcessingException>(() =>
            encryptor.EncryptAsync(Array.Empty<byte>(), new ImageSecurityOptions()));
    }
}
