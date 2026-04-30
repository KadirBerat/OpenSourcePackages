using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Validation;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Tests;

public sealed class DefaultImageValidatorTests
{
    [Fact]
    public async Task ValidateAsync_ReturnsError_WhenMagicBytesDoNotMatchDeclaredImageType()
    {
        var validator = new DefaultImageValidator(Options.Create(new ImageUploaderOptions()));
        await using var stream = new MemoryStream(TestImageData.ValidPng);

        var result = await validator.ValidateAsync(
            new ImageUploadInput
            {
                Stream = stream,
                FileName = "photo.jpg",
                ContentType = "image/jpeg",
                Length = TestImageData.ValidPng.Length
            },
            new ImageUploadRequest());

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("file signature", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task ValidateAsync_ReturnsSuccess_ForValidPng()
    {
        var validator = new DefaultImageValidator(Options.Create(new ImageUploaderOptions()));
        await using var stream = new MemoryStream(TestImageData.ValidPng);

        var result = await validator.ValidateAsync(
            new ImageUploadInput
            {
                Stream = stream,
                FileName = "photo.png",
                ContentType = "image/png",
                Length = TestImageData.ValidPng.Length
            },
            new ImageUploadRequest());

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }
}
