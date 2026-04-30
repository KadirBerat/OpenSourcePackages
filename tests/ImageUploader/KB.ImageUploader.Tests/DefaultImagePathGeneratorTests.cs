using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Paths;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Tests;

public sealed class DefaultImagePathGeneratorTests
{
    [Fact]
    public void GeneratePath_BuildsWebRootPath_FromConfiguredFolders()
    {
        var root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var generator = new DefaultImagePathGenerator(
            new FakeWebHostEnvironment
            {
                ContentRootPath = root,
                WebRootPath = Path.Combine(root, "wwwroot")
            },
            Options.Create(new ImageUploaderOptions
            {
                Storage = new ImageStorageOptions
                {
                    WebRootUploadFolder = "uploads",
                    UseDateFolders = false
                }
            }));

        var result = generator.GeneratePath(new ImageStorageContext
        {
            FileName = "profile-image",
            Extension = ".png",
            ContentType = "image/png",
            Request = new ImageUploadRequest
            {
                Folder = "profiles/team",
                StorageTarget = ImageStorageTarget.WebRoot
            },
            Bytes = TestImageData.ValidPng
        });

        Assert.Equal("/uploads/profiles/team/profile-image.png", result.RelativePath);
        Assert.Equal("uploads/profiles/team/profile-image.png", result.StorageKey);
        Assert.EndsWith(Path.Combine("wwwroot", "uploads", "profiles", "team", "profile-image.png"), result.PhysicalPath);
    }

    [Fact]
    public void GeneratePath_Throws_WhenCustomRootPathIsMissing()
    {
        var generator = new DefaultImagePathGenerator(
            new FakeWebHostEnvironment
            {
                ContentRootPath = Path.GetTempPath(),
                WebRootPath = Path.Combine(Path.GetTempPath(), "wwwroot")
            },
            Options.Create(new ImageUploaderOptions()));

        var exception = Assert.Throws<ImageStorageException>(() => generator.GeneratePath(new ImageStorageContext
        {
            FileName = "image",
            Extension = ".png",
            ContentType = "image/png",
            Request = new ImageUploadRequest
            {
                StorageTarget = ImageStorageTarget.CustomPath
            },
            Bytes = TestImageData.ValidPng
        }));

        Assert.Contains("CustomRootPath", exception.Message, StringComparison.Ordinal);
    }
}
