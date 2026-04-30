using System.Security.Cryptography;
using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Security.Behaviors;
using KB.ImageUploader.Security.Options;

namespace KB.ImageUploader.Security.Tests;

public sealed class ImageEncryptionPipelineBehaviorTests
{
    [Fact]
    public async Task HandleAsync_ReturnsCurrent_WhenSecurityIsDisabled()
    {
        var encryptor = new StubEncryptor();
        var behavior = new ImageEncryptionPipelineBehavior(encryptor);

        var current = CreateCurrentResult();
        var result = await behavior.HandleAsync(current, new ImageUploadRequest());

        Assert.Same(current, result);
        Assert.False(encryptor.Called);
    }

    [Fact]
    public async Task HandleAsync_InvokesEncryptor_WhenModeIsEncrypt()
    {
        var encryptor = new StubEncryptor
        {
            NextResult = new ImageEncryptionResult
            {
                Bytes = new byte[] { 9, 8, 7 },
                Extension = ".kbenc",
                ContentType = "application/octet-stream",
                IsEncrypted = true,
                KeyId = "key-1"
            }
        };

        var behavior = new ImageEncryptionPipelineBehavior(encryptor);
        var result = await behavior.HandleAsync(
            CreateCurrentResult(),
            new ImageUploadRequest
            {
                Security = new ImageSecurityOptions
                {
                    Enabled = true,
                    Mode = ImageSecurityMode.Encrypt
                }
            });

        Assert.True(encryptor.Called);
        Assert.Equal(".kbenc", result.Extension);
        Assert.True(result.IsEncrypted);
        Assert.Equal("key-1", result.SecurityKeyId);
        Assert.Equal(new byte[] { 9, 8, 7 }, result.Bytes);
    }

    private static ImageProcessResult CreateCurrentResult()
    {
        return new ImageProcessResult
        {
            Bytes = TestImageData.ValidPng,
            FileName = "avatar.png",
            Extension = ".png",
            ContentType = "image/png"
        };
    }

    private sealed class StubEncryptor : IImageEncryptor
    {
        public bool Called { get; private set; }
        public ImageEncryptionResult? NextResult { get; set; }

        public Task<ImageEncryptionResult> EncryptAsync(byte[] plainBytes, ImageSecurityOptions options, CancellationToken cancellationToken = default)
        {
            Called = true;
            return Task.FromResult(NextResult ?? new ImageEncryptionResult
            {
                Bytes = plainBytes,
                Extension = ".kbenc",
                ContentType = "application/octet-stream",
                IsEncrypted = true,
                KeyId = options.KeyId
            });
        }
    }
}
