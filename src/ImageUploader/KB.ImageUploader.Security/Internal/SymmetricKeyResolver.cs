using System.Security.Cryptography;
using System.Text;
using KB.ImageUploader.Abstractions.Exceptions;

namespace KB.ImageUploader.Security.Internal;

internal static class SymmetricKeyResolver
{
    public static byte[] ResolveKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ImageProcessingException("Image encryption key is required.");

        var trimmedKey = key.Trim();

        if (TryFromBase64(trimmedKey, out var base64Bytes))
            return Normalize(base64Bytes);

        if (TryFromHex(trimmedKey, out var hexBytes))
            return Normalize(hexBytes);

        return SHA256.HashData(Encoding.UTF8.GetBytes(trimmedKey));
    }

    private static byte[] Normalize(byte[] keyBytes)
    {
        return keyBytes.Length switch
        {
            16 or 24 or 32 => keyBytes,
            _ => SHA256.HashData(keyBytes)
        };
    }

    private static bool TryFromBase64(string value, out byte[] bytes)
    {
        try
        {
            bytes = Convert.FromBase64String(value);
            return bytes.Length > 0;
        }
        catch
        {
            bytes = Array.Empty<byte>();
            return false;
        }
    }

    private static bool TryFromHex(string value, out byte[] bytes)
    {
        bytes = Array.Empty<byte>();

        if (value.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            value = value[2..];

        if (value.Length == 0 || value.Length % 2 != 0)
            return false;

        if (!value.All(Uri.IsHexDigit))
            return false;

        bytes = Convert.FromHexString(value);
        return bytes.Length > 0;
    }
}
