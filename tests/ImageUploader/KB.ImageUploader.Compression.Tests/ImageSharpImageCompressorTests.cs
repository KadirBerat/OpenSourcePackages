using KB.ImageUploader.Abstractions.Constants;
using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Compression.Services;

namespace KB.ImageUploader.Compression.Tests;

public sealed class ImageSharpImageCompressorTests
{
    [Fact]
    public async Task CompressAsync_ConvertsPngToJpeg()
    {
        var compressor = new ImageSharpImageCompressor();

        var result = await compressor.CompressAsync(
            new ImageProcessResult
            {
                Bytes = TestImageData.ValidPng,
                FileName = "avatar.png",
                Extension = ".png",
                ContentType = ImageContentTypes.Png
            },
            new ImageCompressionOptions
            {
                Enabled = true,
                OutputFormat = ImageOutputFormat.Jpeg,
                Quality = 80
            });

        Assert.Equal(".jpg", result.Extension);
        Assert.Equal(ImageContentTypes.Jpeg, result.ContentType);
        Assert.True(result.Bytes.Length > 0);
        Assert.Equal(new byte[] { 0xFF, 0xD8, 0xFF }, result.Bytes[..3]);
    }

    [Fact]
    public async Task CompressAsync_ReturnsInput_WhenDisabled()
    {
        var compressor = new ImageSharpImageCompressor();
        var input = new ImageProcessResult
        {
            Bytes = TestImageData.ValidPng,
            FileName = "avatar.png",
            Extension = ".png",
            ContentType = ImageContentTypes.Png
        };

        var result = await compressor.CompressAsync(input, new ImageCompressionOptions { Enabled = false });

        Assert.Same(input, result);
    }
}
