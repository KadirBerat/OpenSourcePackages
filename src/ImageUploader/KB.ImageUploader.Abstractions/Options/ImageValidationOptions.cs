using KB.ImageUploader.Abstractions.Constants;

namespace KB.ImageUploader.Abstractions.Options;

public sealed class ImageValidationOptions
{
    public long MaxFileSizeInBytes { get; set; } = ImageUploaderDefaults.DefaultMaxFileSizeInBytes;

    public string[] AllowedExtensions { get; set; } = ImageFileExtensions.DefaultAllowed;

    public string[] AllowedContentTypes { get; set; } = ImageContentTypes.DefaultAllowed;

    public bool ValidateFileExtension { get; set; } = true;

    public bool ValidateContentType { get; set; } = true;

    public bool ValidateMagicBytes { get; set; } = true;

    public bool AllowSvg { get; set; } = false;

    public bool AllowEmptyFile { get; set; } = false;
}
