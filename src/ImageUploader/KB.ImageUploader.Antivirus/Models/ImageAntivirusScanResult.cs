namespace KB.ImageUploader.Antivirus.Models;

public sealed class ImageAntivirusScanResult
{
    public bool IsClean { get; init; }

    public bool IsInfected => !IsClean;

    public string? Signature { get; init; }

    public int? MatchIndex { get; init; }

    public static ImageAntivirusScanResult Clean() => new() { IsClean = true };

    public static ImageAntivirusScanResult Infected(string signature, int matchIndex) => new()
    {
        IsClean = false,
        Signature = signature,
        MatchIndex = matchIndex
    };
}
