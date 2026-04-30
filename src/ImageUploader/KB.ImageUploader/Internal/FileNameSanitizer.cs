namespace KB.ImageUploader.Internal;

internal static class FileNameSanitizer
{
    public static string SanitizeFileNameWithoutExtension(string? fileName)
    {
        var name = string.IsNullOrWhiteSpace(fileName)
            ? $"image-{Guid.NewGuid():N}"
            : Path.GetFileNameWithoutExtension(fileName);

        return SanitizeSegment(name);
    }

    public static string SanitizeSegment(string? segment)
    {
        if (string.IsNullOrWhiteSpace(segment))
            return string.Empty;

        segment = segment.Trim();

        foreach (var invalidChar in Path.GetInvalidFileNameChars())
            segment = segment.Replace(invalidChar, '-');

        segment = segment.Replace("..", "-")
                         .Replace('/', '-')
                         .Replace('\\', '-')
                         .Trim('-', ' ', '.');

        return string.IsNullOrWhiteSpace(segment)
            ? $"image-{Guid.NewGuid():N}"
            : segment;
    }

    public static IReadOnlyList<string> SanitizeFolderSegments(string? folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
            return Array.Empty<string>();

        return folder
            .Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(SanitizeSegment)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToArray();
    }
}
