using System.Security.Cryptography;
using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Extensions;
using KB.ImageUploader.Security.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace KB.ImageUploader.Security.Tests;

public sealed class SecurityIntegrationTests
{
    [Fact]
    public async Task UploadAsync_EncryptsAndCanBeDecrypted()
    {
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

        var tempRoot = CreateTempRoot();

        try
        {
            using var provider = new ServiceCollection()
                .AddSingleton<IWebHostEnvironment>(new FakeWebHostEnvironment
                {
                    ContentRootPath = tempRoot,
                    WebRootPath = Path.Combine(tempRoot, "wwwroot")
                })
                .AddKBImageUploader()
                .AddKBImageUploaderSecurity(options =>
                {
                    options.Key = key;
                    options.KeyId = "integration-key";
                })
                .BuildServiceProvider();

            using var scope = provider.CreateScope();
            var uploader = scope.ServiceProvider.GetRequiredService<IImageUploader>();
            var decryptor = scope.ServiceProvider.GetRequiredService<IImageDecryptor>();

            var result = await uploader.UploadAsync(
                new ImageUploadInput
                {
                    Stream = new MemoryStream(TestImageData.ValidPng),
                    FileName = "avatar.png",
                    ContentType = "image/png",
                    Length = TestImageData.ValidPng.Length
                },
                new ImageUploadRequest
                {
                    StorageTarget = ImageStorageTarget.None,
                    ReturnBytes = true,
                    Security = new ImageSecurityOptions
                    {
                        Enabled = true,
                        Mode = ImageSecurityMode.Encrypt
                    }
                });

            Assert.True(result.Success, result.ErrorMessage);
            Assert.True(result.IsEncrypted);
            Assert.Equal(".kbenc", result.Extension);
            Assert.Equal("integration-key", result.SecurityKeyId);
            Assert.NotNull(result.Bytes);

            var decrypted = await decryptor.DecryptAsync(result.Bytes!, new ImageSecurityOptions { Enabled = true });
            Assert.Equal(TestImageData.ValidPng, decrypted);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, recursive: true);
        }
    }

    private static string CreateTempRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "KB.ImageUploader.Security.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }
}
