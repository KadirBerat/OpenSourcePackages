using KB.ImageUploader.Abstractions.Constants;

namespace KB.ImageUploader.Abstractions.Options;

public sealed class ImageStorageOptions
{
    public string WebRootUploadFolder { get; set; } = ImageUploaderDefaults.DefaultWebRootUploadFolder;

    public string AppDataFolderName { get; set; } = ImageUploaderDefaults.DefaultAppDataFolderName;

    public string? CustomRootPath { get; set; }

    public bool CreateFolderIfNotExists { get; set; } = true;

    public bool UseDateFolders { get; set; } = false;

    public string DateFolderFormat { get; set; } = ImageUploaderDefaults.DefaultDateFolderFormat;
}
