using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Antivirus.Interfaces;
using KB.ImageUploader.Antivirus.Options;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Antivirus.Behaviors;

public sealed class ImageAntivirusPipelineBehavior : IImagePipelineBehavior
{
    private readonly IImageAntivirusScanner _scanner;
    private readonly ImageAntivirusOptions _options;

    public int Order => 50;

    public ImageAntivirusPipelineBehavior(
        IImageAntivirusScanner scanner,
        IOptions<ImageAntivirusOptions> options)
    {
        _scanner = scanner;
        _options = options.Value;
    }

    public async Task<ImageProcessResult> HandleAsync(
        ImageProcessResult current,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled || current.Bytes.Length == 0)
            return current;

        var scanResult = await _scanner.ScanAsync(current.Bytes, cancellationToken);

        if (scanResult.IsInfected)
        {
            var signature = string.IsNullOrWhiteSpace(scanResult.Signature)
                ? "unknown"
                : scanResult.Signature;

            throw new ImageValidationException(
                $"Malware signature detected: {signature}.",
                new[] { $"Malware signature detected: {signature}." });
        }

        return current;
    }
}
