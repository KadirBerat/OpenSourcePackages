using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Tests;

public sealed class ImageUploaderIntegrationTests
{
    [Fact]
    public async Task UploadAsync_SavesFileToWebRoot_WhenUsingConfiguredServices()
    {
        var tempRoot = CreateTempRoot();

        try
        {
            using var provider = BuildServiceProvider(tempRoot);
            using var scope = provider.CreateScope();
            var uploader = scope.ServiceProvider.GetRequiredService<IImageUploader>();

            await using var stream = new MemoryStream(TestImageData.ValidPng);
            var result = await uploader.UploadAsync(
                new ImageUploadInput
                {
                    Stream = stream,
                    FileName = "avatar.png",
                    ContentType = "image/png",
                    Length = TestImageData.ValidPng.Length
                },
                new ImageUploadRequest
                {
                    StorageTarget = ImageStorageTarget.WebRoot,
                    Folder = "profiles",
                    FileName = "avatar",
                    GenerateUniqueFileName = false,
                    ProcessMode = ImageProcessMode.Original,
                    OutputFormat = ImageOutputFormat.Original
                });

            Assert.True(result.Success, result.ErrorMessage);
            Assert.Equal("/uploads/profiles/avatar.png", result.RelativePath);
            Assert.NotNull(result.PhysicalPath);
            Assert.True(File.Exists(result.PhysicalPath));
            Assert.Equal(TestImageData.ValidPng, await File.ReadAllBytesAsync(result.PhysicalPath));
        }
        finally
        {
            DeleteTempRoot(tempRoot);
        }
    }

    [Fact]
    public async Task UploadFromBase64Async_ReturnsBytes_WhenTargetIsNone()
    {
        var tempRoot = CreateTempRoot();

        try
        {
            using var provider = BuildServiceProvider(tempRoot);
            using var scope = provider.CreateScope();
            var uploader = scope.ServiceProvider.GetRequiredService<IImageUploader>();

            var result = await uploader.UploadFromBase64Async(
                TestImageData.ValidPngDataUri,
                new ImageUploadRequest
                {
                    StorageTarget = ImageStorageTarget.None,
                    ReturnBytes = true,
                    GenerateUniqueFileName = false
                });

            Assert.True(result.Success, result.ErrorMessage);
            Assert.NotNull(result.Bytes);
            Assert.Equal(TestImageData.ValidPng, result.Bytes);
            Assert.Equal("image/png", result.ContentType);
            Assert.Equal(".png", result.Extension);
        }
        finally
        {
            DeleteTempRoot(tempRoot);
        }
    }

    [Fact]
    public void AddKBImageUploader_BindsOptionsFromConfiguration()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["KB:ImageUploader:Validation:MaxFileSizeInBytes"] = "12345",
                ["KB:ImageUploader:Storage:WebRootUploadFolder"] = "uploads",
                ["KB:ImageUploader:Storage:UseDateFolders"] = "true",
                ["KB:ImageUploader:Processing:DefaultJpegQuality"] = "77",
                ["KB:ImageUploader:Compression:Enabled"] = "true",
                ["KB:ImageUploader:Compression:Quality"] = "66",
                ["KB:ImageUploader:Security:Enabled"] = "true",
                ["KB:ImageUploader:Security:Mode"] = "Encrypt",
                ["KB:ImageUploader:Security:KeyId"] = "cfg-v1"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddKBImageUploader(configuration);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<ImageUploaderOptions>>().Value;

        Assert.Equal(12345, options.Validation.MaxFileSizeInBytes);
        Assert.Equal("uploads", options.Storage.WebRootUploadFolder);
        Assert.True(options.Storage.UseDateFolders);
        Assert.Equal(77, options.Processing.DefaultJpegQuality);
        Assert.True(options.Compression.Enabled);
        Assert.Equal(66, options.Compression.Quality);
        Assert.True(options.Security.Enabled);
        Assert.Equal("cfg-v1", options.Security.KeyId);
    }

    private static ServiceProvider BuildServiceProvider(string tempRoot)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IWebHostEnvironment>(new FakeWebHostEnvironment
        {
            ContentRootPath = tempRoot,
            WebRootPath = Path.Combine(tempRoot, "wwwroot")
        });

        services.AddKBImageUploader(options =>
        {
            options.Storage.WebRootUploadFolder = "uploads";
            options.Storage.UseDateFolders = false;
        });

        return services.BuildServiceProvider();
    }

    private static string CreateTempRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "KB.ImageUploader.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static void DeleteTempRoot(string path)
    {
        if (Directory.Exists(path))
            Directory.Delete(path, recursive: true);
    }
}
