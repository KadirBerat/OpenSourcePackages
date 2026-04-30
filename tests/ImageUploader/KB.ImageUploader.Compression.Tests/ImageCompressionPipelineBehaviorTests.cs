using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Compression.Behaviors;

namespace KB.ImageUploader.Compression.Tests;

public sealed class ImageCompressionPipelineBehaviorTests
{
    [Fact]
    public async Task HandleAsync_ReturnsCurrent_WhenCompressionIsDisabled()
    {
        var compressor = new StubCompressor();
        var behavior = new ImageCompressionPipelineBehavior(compressor);

        var current = CreateCurrentResult();
        var result = await behavior.HandleAsync(current, new ImageUploadRequest());

        Assert.Same(current, result);
        Assert.False(compressor.Called);
    }

    [Fact]
    public async Task HandleAsync_InvokesCompressor_WhenCompressionIsEnabled()
    {
        var compressor = new StubCompressor
        {
            NextResult = CreateCurrentResult().WithBytes(new byte[] { 1, 2, 3 }, extension: ".jpg", contentType: "image/jpeg")
        };

        var behavior = new ImageCompressionPipelineBehavior(compressor);
        var result = await behavior.HandleAsync(
            CreateCurrentResult(),
            new ImageUploadRequest
            {
                Compression = new ImageCompressionOptions { Enabled = true }
            });

        Assert.True(compressor.Called);
        Assert.Equal(new byte[] { 1, 2, 3 }, result.Bytes);
        Assert.Equal(".jpg", result.Extension);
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

    private sealed class StubCompressor : IImageCompressor
    {
        public bool Called { get; private set; }
        public ImageProcessResult? NextResult { get; set; }

        public Task<ImageProcessResult> CompressAsync(ImageProcessResult input, ImageCompressionOptions options, CancellationToken cancellationToken = default)
        {
            Called = true;
            return Task.FromResult(NextResult ?? input);
        }
    }
}
