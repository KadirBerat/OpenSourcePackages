using KB.ImageUploader.Abstractions.Exceptions;

namespace KB.ImageUploader.Internal;

internal static class StreamUtilities
{
    public static async Task<byte[]> ReadAllBytesAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        if (stream.CanSeek)
            stream.Position = 0;

        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream, cancellationToken);

        if (stream.CanSeek)
            stream.Position = 0;

        return memoryStream.ToArray();
    }

    public static async Task<byte[]> ReadAllBytesWithLimitAsync(
        Stream stream,
        long maxBytes,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        var buffer = new byte[81920];
        long totalRead = 0;

        using var memoryStream = new MemoryStream();

        while (true)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken);
            if (read == 0)
                break;

            totalRead += read;

            if (totalRead > maxBytes)
                throw new ImageValidationException($"Image size exceeds the allowed limit of {maxBytes} bytes.");

            await memoryStream.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
        }

        return memoryStream.ToArray();
    }
}
