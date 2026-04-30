using System.Buffers.Binary;
using System.Text;
using KB.ImageUploader.Abstractions.Exceptions;

namespace KB.ImageUploader.Security.Internal;

internal static class EncryptedImagePackage
{
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("KBIMGSEC");
    private const byte Version = 1;

    public static byte[] Pack(
        byte[] cipherText,
        byte[] nonce,
        byte[] tag,
        string keyId,
        string algorithm)
    {
        var keyIdBytes = Encoding.UTF8.GetBytes(keyId);
        var algorithmBytes = Encoding.UTF8.GetBytes(algorithm);

        if (keyIdBytes.Length > ushort.MaxValue)
            throw new ImageProcessingException("KeyId is too long.");

        if (algorithmBytes.Length > ushort.MaxValue)
            throw new ImageProcessingException("Algorithm name is too long.");

        using var output = new MemoryStream();

        output.Write(Magic);
        output.WriteByte(Version);
        WriteUInt16(output, (ushort)keyIdBytes.Length);
        WriteUInt16(output, (ushort)algorithmBytes.Length);
        output.WriteByte((byte)nonce.Length);
        output.WriteByte((byte)tag.Length);

        output.Write(keyIdBytes);
        output.Write(algorithmBytes);
        output.Write(nonce);
        output.Write(tag);
        output.Write(cipherText);

        return output.ToArray();
    }

    public static EncryptedImagePackageData Unpack(byte[] packageBytes)
    {
        if (packageBytes.Length < Magic.Length + 7)
            throw new ImageProcessingException("Encrypted image package is invalid or too short.");

        var offset = 0;

        for (var i = 0; i < Magic.Length; i++)
        {
            if (packageBytes[offset + i] != Magic[i])
                throw new ImageProcessingException("Encrypted image package magic header is invalid.");
        }

        offset += Magic.Length;

        var version = packageBytes[offset++];
        if (version != Version)
            throw new ImageProcessingException($"Unsupported encrypted image package version: {version}.");

        var keyIdLength = ReadUInt16(packageBytes, ref offset);
        var algorithmLength = ReadUInt16(packageBytes, ref offset);
        var nonceLength = packageBytes[offset++];
        var tagLength = packageBytes[offset++];

        var minimumLength = offset + keyIdLength + algorithmLength + nonceLength + tagLength;
        if (packageBytes.Length <= minimumLength)
            throw new ImageProcessingException("Encrypted image package does not contain cipher text.");

        var keyId = Encoding.UTF8.GetString(packageBytes, offset, keyIdLength);
        offset += keyIdLength;

        var algorithm = Encoding.UTF8.GetString(packageBytes, offset, algorithmLength);
        offset += algorithmLength;

        var nonce = packageBytes.AsSpan(offset, nonceLength).ToArray();
        offset += nonceLength;

        var tag = packageBytes.AsSpan(offset, tagLength).ToArray();
        offset += tagLength;

        var cipherText = packageBytes.AsSpan(offset).ToArray();

        return new EncryptedImagePackageData(
            CipherText: cipherText,
            Nonce: nonce,
            Tag: tag,
            KeyId: keyId,
            Algorithm: algorithm);
    }

    private static void WriteUInt16(Stream stream, ushort value)
    {
        Span<byte> buffer = stackalloc byte[2];
        BinaryPrimitives.WriteUInt16BigEndian(buffer, value);
        stream.Write(buffer);
    }

    private static ushort ReadUInt16(byte[] bytes, ref int offset)
    {
        var value = BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(offset, 2));
        offset += 2;
        return value;
    }
}

internal sealed record EncryptedImagePackageData(
    byte[] CipherText,
    byte[] Nonce,
    byte[] Tag,
    string KeyId,
    string Algorithm);
