using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Compression.Extensions;
using KB.ImageUploader.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace KB.ImageUploader.Compression.Tests;

public sealed class CompressionIntegrationTests
{
    [Fact]
    public async Task UploadAsync_CompressesBytes_WhenCompressionIsEnabled()
    {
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
                .AddKBImageUploaderCompression()
                .BuildServiceProvider();

            using var scope = provider.CreateScope();
            var uploader = scope.ServiceProvider.GetRequiredService<IImageUploader>();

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
                    Compression = new ImageCompressionOptions
                    {
                        Enabled = true,
                        OutputFormat = ImageOutputFormat.Jpeg,
                        Quality = 75
                    }
                });

            Assert.True(result.Success, result.ErrorMessage);
            Assert.Equal(".jpg", result.Extension);
            Assert.Equal("image/jpeg", result.ContentType);
            Assert.NotNull(result.Bytes);
            Assert.Equal(new byte[] { 0xFF, 0xD8, 0xFF }, result.Bytes![..3]);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, recursive: true);
        }
    }

    private static string CreateTempRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "KB.ImageUploader.Compression.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }
}
