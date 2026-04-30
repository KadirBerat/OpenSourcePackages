using System.Text;

namespace KB.ImageUploader.Antivirus.Tests;

internal static class TestVectors
{
    public const string EicarSignature = "X5O!P%@AP[4\\PZX54(P^)7CC)7}$EICAR-STANDARD-ANTIVIRUS-TEST-FILE!$H+H*";

    public static readonly byte[] CleanBytes = Encoding.ASCII.GetBytes("clean-image-bytes");
    public static readonly byte[] InfectedBytes = Encoding.ASCII.GetBytes($"prefix-{EicarSignature}-suffix");
}
