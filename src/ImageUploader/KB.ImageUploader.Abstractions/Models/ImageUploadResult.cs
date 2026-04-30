namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageUploadResult
{
    public bool Success { get; init; }

    public string? FileName { get; init; }

    public string? OriginalFileName { get; init; }

    public string? Extension { get; init; }

    public string? ContentType { get; init; }

    public string? RelativePath { get; init; }

    public string? PhysicalPath { get; init; }

    public string? StorageKey { get; init; }

    public string? Base64 { get; init; }

    public byte[]? Bytes { get; init; }

    public long SizeInBytes { get; init; }

    public int? Width { get; init; }

    public int? Height { get; init; }

    public bool IsEncrypted { get; init; }

    public string? SecurityKeyId { get; init; }

    public string? ErrorMessage { get; init; }

    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public static ImageUploadResult Ok(
        string? fileName = null,
        string? originalFileName = null,
        string? extension = null,
        string? contentType = null,
        string? relativePath = null,
        string? physicalPath = null,
        string? storageKey = null,
        string? base64 = null,
        byte[]? bytes = null,
        long sizeInBytes = 0,
        int? width = null,
        int? height = null,
        bool isEncrypted = false,
        string? securityKeyId = null)
    {
        return new ImageUploadResult
        {
            Success = true,
            FileName = fileName,
            OriginalFileName = originalFileName,
            Extension = extension,
            ContentType = contentType,
            RelativePath = relativePath,
            PhysicalPath = physicalPath,
            StorageKey = storageKey,
            Base64 = base64,
            Bytes = bytes,
            SizeInBytes = sizeInBytes == 0 ? bytes?.Length ?? 0 : sizeInBytes,
            Width = width,
            Height = height,
            IsEncrypted = isEncrypted,
            SecurityKeyId = securityKeyId
        };
    }

    public static ImageUploadResult Fail(string errorMessage)
    {
        return new ImageUploadResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            Errors = new[] { errorMessage }
        };
    }

    public static ImageUploadResult Fail(IEnumerable<string> errors)
    {
        var errorArray = errors.ToArray();

        return new ImageUploadResult
        {
            Success = false,
            ErrorMessage = string.Join(", ", errorArray),
            Errors = errorArray
        };
    }
}
