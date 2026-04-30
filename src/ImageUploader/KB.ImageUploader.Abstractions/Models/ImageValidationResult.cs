namespace KB.ImageUploader.Abstractions.Models;

public sealed class ImageValidationResult
{
    public bool IsValid => Errors.Count == 0;

    public List<string> Errors { get; } = new();

    public static ImageValidationResult Success()
    {
        return new ImageValidationResult();
    }

    public static ImageValidationResult Fail(params string[] errors)
    {
        var result = new ImageValidationResult();
        result.Errors.AddRange(errors);
        return result;
    }

    public static ImageValidationResult Fail(IEnumerable<string> errors)
    {
        var result = new ImageValidationResult();
        result.Errors.AddRange(errors);
        return result;
    }
}
