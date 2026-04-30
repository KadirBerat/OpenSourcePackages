namespace KB.ImageUploader.Abstractions.Exceptions;

public sealed class ImageProcessingException : ImageUploadException
{
    public ImageProcessingException()
    {
    }

    public ImageProcessingException(string message)
        : base(message)
    {
    }

    public ImageProcessingException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
