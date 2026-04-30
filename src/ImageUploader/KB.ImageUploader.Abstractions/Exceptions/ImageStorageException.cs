namespace KB.ImageUploader.Abstractions.Exceptions;

public sealed class ImageStorageException : ImageUploadException
{
    public ImageStorageException()
    {
    }

    public ImageStorageException(string message)
        : base(message)
    {
    }

    public ImageStorageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
