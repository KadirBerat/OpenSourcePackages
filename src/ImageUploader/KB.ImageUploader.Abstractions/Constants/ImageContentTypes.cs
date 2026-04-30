namespace KB.ImageUploader.Abstractions.Constants;

public static class ImageContentTypes
{
    public const string Jpeg = "image/jpeg";

    public const string Png = "image/png";

    public const string Webp = "image/webp";

    public const string Gif = "image/gif";

    public const string Bmp = "image/bmp";

    public const string Svg = "image/svg+xml";

    public const string OctetStream = "application/octet-stream";

    public static readonly string[] DefaultAllowed =
    {
        Jpeg,
        Png,
        Webp
    };
}
