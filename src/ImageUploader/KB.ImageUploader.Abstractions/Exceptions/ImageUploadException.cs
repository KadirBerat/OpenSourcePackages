namespace KB.ImageUploader.Abstractions.Exceptions;

public class ImageUploadException : Exception
{
    public string? ErrorCode { get; }

    public ImageUploadException()
    {
    }

    public ImageUploadException(string message)
        : base(message)
    {
    }

    public ImageUploadException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public ImageUploadException(string message, string? errorCode)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public ImageUploadException(string message, string? errorCode, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}
