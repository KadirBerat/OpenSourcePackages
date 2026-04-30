using System.Text;
using KB.ImageUploader.Antivirus.Interfaces;
using KB.ImageUploader.Antivirus.Models;
using KB.ImageUploader.Antivirus.Options;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Antivirus.Services;

public sealed class DefaultImageAntivirusScanner : IImageAntivirusScanner
{
    private readonly ImageAntivirusOptions _options;

    public DefaultImageAntivirusScanner(IOptions<ImageAntivirusOptions> options)
    {
        _options = options.Value;
    }

    public Task<ImageAntivirusScanResult> ScanAsync(byte[] bytes, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        cancellationToken.ThrowIfCancellationRequested();

        if (bytes.Length == 0 || !_options.Enabled || _options.Signatures.Length == 0)
            return Task.FromResult(ImageAntivirusScanResult.Clean());

        var content = Encoding.ASCII.GetString(bytes);
        var comparison = _options.CaseSensitive
            ? StringComparison.Ordinal
            : StringComparison.OrdinalIgnoreCase;

        foreach (var signature in _options.Signatures)
        {
            if (string.IsNullOrWhiteSpace(signature))
                continue;

            var matchIndex = content.IndexOf(signature, comparison);
            if (matchIndex >= 0)
                return Task.FromResult(ImageAntivirusScanResult.Infected(signature, matchIndex));
        }

        return Task.FromResult(ImageAntivirusScanResult.Clean());
    }
}
