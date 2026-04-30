namespace KB.ImageUploader.Abstractions.Exceptions;

public sealed class ImageValidationException : ImageUploadException
{
    public IReadOnlyList<string> Errors { get; }

    public ImageValidationException(string message)
        : base(message)
    {
        Errors = Array.Empty<string>();
    }

    public ImageValidationException(IEnumerable<string> errors)
        : base("Image validation failed.")
    {
        Errors = errors.ToArray();
    }

    public ImageValidationException(string message, IEnumerable<string> errors)
        : base(message)
    {
        Errors = errors.ToArray();
    }
}
