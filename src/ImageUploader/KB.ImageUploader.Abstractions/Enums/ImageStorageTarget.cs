namespace KB.ImageUploader.Abstractions.Enums;

public enum ImageStorageTarget
{
    None = 0,

    WebRoot = 1,

    AppData = 2,

    CustomPath = 3,

    Base64 = 4,

    MinIO = 5
}
