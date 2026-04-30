using KB.ImageUploader.Abstractions.Constants;
using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Compression.Internal;

internal static class ImageCompressionFormatMapper
{
    public static string GetExtension(ImageOutputFormat outputFormat, string fallbackExtension)
    {
        return outputFormat switch
        {
            ImageOutputFormat.Jpeg => ImageFileExtensions.Jpg,
            ImageOutputFormat.Png => ImageFileExtensions.Png,
            ImageOutputFormat.Webp => ImageFileExtensions.Webp,
            _ => NormalizeExtension(fallbackExtension)
        };
    }

    public static string GetContentType(ImageOutputFormat outputFormat, string fallbackContentType)
    {
        return outputFormat switch
        {
            ImageOutputFormat.Jpeg => ImageContentTypes.Jpeg,
            ImageOutputFormat.Png => ImageContentTypes.Png,
            ImageOutputFormat.Webp => ImageContentTypes.Webp,
            _ => string.IsNullOrWhiteSpace(fallbackContentType)
                ? ImageContentTypes.OctetStream
                : fallbackContentType
        };
    }

    public static ImageOutputFormat FromExtension(string extension)
    {
        extension = NormalizeExtension(extension).ToLowerInvariant();

        return extension switch
        {
            ImageFileExtensions.Jpg or ImageFileExtensions.Jpeg => ImageOutputFormat.Jpeg,
            ImageFileExtensions.Png => ImageOutputFormat.Png,
            ImageFileExtensions.Webp => ImageOutputFormat.Webp,
            _ => ImageOutputFormat.Original
        };
    }

    private static string NormalizeExtension(string extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
            return ImageFileExtensions.Jpg;

        return extension.StartsWith('.')
            ? extension
            : $".{extension}";
    }
}
