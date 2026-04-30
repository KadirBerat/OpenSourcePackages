using KB.ImageUploader.Base64;

namespace KB.ImageUploader.Tests;

public sealed class DefaultImageBase64ConverterTests
{
    [Fact]
    public async Task ToBase64Async_ReturnsDataUriPrefix()
    {
        var converter = new DefaultImageBase64Converter();

        var base64 = await converter.ToBase64Async(TestImageData.ValidPng, "image/png");

        Assert.StartsWith("data:image/png;base64,", base64);
    }

    [Fact]
    public async Task FromBase64Async_RoundTripsImageBytes()
    {
        var converter = new DefaultImageBase64Converter();

        var image = await converter.FromBase64Async(TestImageData.ValidPngDataUri, "avatar");

        Assert.Equal(TestImageData.ValidPng, image.Bytes);
        Assert.Equal("avatar.png", image.FileName);
        Assert.Equal("image/png", image.ContentType);
        Assert.Equal(".png", image.Extension);
    }
}
