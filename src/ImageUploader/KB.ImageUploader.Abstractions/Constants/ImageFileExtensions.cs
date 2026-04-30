namespace KB.ImageUploader.Abstractions.Constants;

public static class ImageFileExtensions
{
    public const string Jpg = ".jpg";

    public const string Jpeg = ".jpeg";

    public const string Png = ".png";

    public const string Webp = ".webp";

    public const string Gif = ".gif";

    public const string Bmp = ".bmp";

    public const string Svg = ".svg";

    public static readonly string[] DefaultAllowed =
    {
        Jpg,
        Jpeg,
        Png,
        Webp
    };
}
