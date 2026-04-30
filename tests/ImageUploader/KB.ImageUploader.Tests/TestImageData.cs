using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;

namespace KB.ImageUploader.Tests;

internal static class TestImageData
{
    public static readonly byte[] ValidPng = CreateValidPng();
    public static readonly string ValidPngDataUri = $"data:image/png;base64,{Convert.ToBase64String(ValidPng)}";

    private static byte[] CreateValidPng()
    {
        using var image = new Image<Rgba32>(2, 2);
        image[0, 0] = new Rgba32(255, 0, 0, 255);
        image[1, 0] = new Rgba32(0, 255, 0, 255);
        image[0, 1] = new Rgba32(0, 0, 255, 255);
        image[1, 1] = new Rgba32(255, 255, 255, 255);

        using var stream = new MemoryStream();
        image.Save(stream, new PngEncoder());
        return stream.ToArray();
    }
}
