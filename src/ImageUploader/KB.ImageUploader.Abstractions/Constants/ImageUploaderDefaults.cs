namespace KB.ImageUploader.Abstractions.Constants;

public static class ImageUploaderDefaults
{
    public const string DefaultWebRootUploadFolder = "uploads";

    public const string DefaultAppDataFolderName = "App_Data";

    public const string DefaultCustomFolderName = "images";

    public const long DefaultMaxFileSizeInBytes = 5 * 1024 * 1024;

    public const int DefaultJpegQuality = 85;

    public const int DefaultWebpQuality = 80;

    public const string DefaultEncryptedFileExtension = ".kbenc";

    public const string DefaultStorageKeySeparator = "/";

    public const string DefaultDateFolderFormat = "yyyy/MM/dd";
}
