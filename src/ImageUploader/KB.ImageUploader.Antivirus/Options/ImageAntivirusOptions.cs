namespace KB.ImageUploader.Antivirus.Options;

public sealed class ImageAntivirusOptions
{
    public ImageAntivirusScannerMode Mode { get; set; } = ImageAntivirusScannerMode.Signature;

    public bool Enabled { get; set; } = false;

    public string[] Signatures { get; set; } = DefaultSignatures;

    public bool CaseSensitive { get; set; } = false;

    public string? CommandPath { get; set; }

    public string ArgumentsFormat { get; set; } = "\"{path}\"";

    public string? TemporaryFileExtension { get; set; } = ".scan";

    public int TimeoutInSeconds { get; set; } = 30;

    public int[] CleanExitCodes { get; set; } = [0];

    public int[] InfectedExitCodes { get; set; } = [1];

    public static readonly string[] DefaultSignatures =
    {
        "X5O!P%@AP[4\\PZX54(P^)7CC)7}$EICAR-STANDARD-ANTIVIRUS-TEST-FILE!$H+H*"
    };
}
