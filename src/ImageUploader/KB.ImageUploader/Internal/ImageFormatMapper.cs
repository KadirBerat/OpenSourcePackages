using KB.ImageUploader.Abstractions.Constants;
using KB.ImageUploader.Abstractions.Enums;

namespace KB.ImageUploader.Internal;

internal static class ImageFormatMapper
{
    public static string? GetContentTypeFromExtension(string? extension)
    {
        extension = NormalizeExtension(extension);

        return extension switch
        {
            ImageFileExtensions.Jpg or ImageFileExtensions.Jpeg => ImageContentTypes.Jpeg,
            ImageFileExtensions.Png => ImageContentTypes.Png,
            ImageFileExtensions.Webp => ImageContentTypes.Webp,
            ImageFileExtensions.Gif => ImageContentTypes.Gif,
            ImageFileExtensions.Bmp => ImageContentTypes.Bmp,
            ImageFileExtensions.Svg => ImageContentTypes.Svg,
            _ => null
        };
    }

    public static string? GetExtensionFromContentType(string? contentType)
    {
        contentType = NormalizeContentType(contentType);

        return contentType switch
        {
            ImageContentTypes.Jpeg => ImageFileExtensions.Jpg,
            ImageContentTypes.Png => ImageFileExtensions.Png,
            ImageContentTypes.Webp => ImageFileExtensions.Webp,
            ImageContentTypes.Gif => ImageFileExtensions.Gif,
            ImageContentTypes.Bmp => ImageFileExtensions.Bmp,
            ImageContentTypes.Svg => ImageFileExtensions.Svg,
            _ => null
        };
    }

    public static string GetExtensionFromOutputFormat(ImageOutputFormat outputFormat, string? originalExtension = null)
    {
        if (outputFormat == ImageOutputFormat.Original)
        {
            var normalized = NormalizeExtension(originalExtension);
            if (!string.IsNullOrWhiteSpace(normalized))
                return normalized;
        }

        return outputFormat switch
        {
            ImageOutputFormat.Jpeg => ImageFileExtensions.Jpg,
            ImageOutputFormat.Png => ImageFileExtensions.Png,
            ImageOutputFormat.Webp => ImageFileExtensions.Webp,
            _ => ImageFileExtensions.Webp
        };
    }

    public static string GetContentTypeFromOutputFormat(ImageOutputFormat outputFormat, string? originalContentType = null, string? originalExtension = null)
    {
        if (outputFormat == ImageOutputFormat.Original)
        {
            if (!string.IsNullOrWhiteSpace(originalContentType))
                return NormalizeContentType(originalContentType)!;

            var fromExtension = GetContentTypeFromExtension(originalExtension);
            if (!string.IsNullOrWhiteSpace(fromExtension))
                return fromExtension;
        }

        return outputFormat switch
        {
            ImageOutputFormat.Jpeg => ImageContentTypes.Jpeg,
            ImageOutputFormat.Png => ImageContentTypes.Png,
            ImageOutputFormat.Webp => ImageContentTypes.Webp,
            _ => ImageContentTypes.Webp
        };
    }

    public static ImageOutputFormat ResolveOutputFormat(
        ImageOutputFormat requestedFormat,
        ImageOutputFormat defaultFormat,
        string? originalExtension)
    {
        if (requestedFormat != ImageOutputFormat.Original)
            return requestedFormat;

        var fromExtension = NormalizeExtension(originalExtension) switch
        {
            ImageFileExtensions.Jpg or ImageFileExtensions.Jpeg => ImageOutputFormat.Jpeg,
            ImageFileExtensions.Png => ImageOutputFormat.Png,
            ImageFileExtensions.Webp => ImageOutputFormat.Webp,
            _ => ImageOutputFormat.Original
        };

        if (fromExtension != ImageOutputFormat.Original)
            return fromExtension;

        return defaultFormat == ImageOutputFormat.Original
            ? ImageOutputFormat.Webp
            : defaultFormat;
    }

    public static string? DetectContentTypeFromMagicBytes(byte[] bytes)
    {
        if (bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            return ImageContentTypes.Jpeg;

        if (bytes.Length >= 8 &&
            bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47 &&
            bytes[4] == 0x0D && bytes[5] == 0x0A && bytes[6] == 0x1A && bytes[7] == 0x0A)
            return ImageContentTypes.Png;

        if (bytes.Length >= 12 &&
            bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
            bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50)
            return ImageContentTypes.Webp;

        if (bytes.Length >= 6 &&
            bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x38 &&
            (bytes[4] == 0x37 || bytes[4] == 0x39) && bytes[5] == 0x61)
            return ImageContentTypes.Gif;

        if (bytes.Length >= 2 && bytes[0] == 0x42 && bytes[1] == 0x4D)
            return ImageContentTypes.Bmp;

        return null;
    }

    public static string? NormalizeExtension(string? extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
            return null;

        extension = extension.Trim().ToLowerInvariant();
        return extension.StartsWith('.') ? extension : $".{extension}";
    }

    public static string? NormalizeContentType(string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
            return null;

        return contentType.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[0]
            .ToLowerInvariant();
    }
}
