using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Antivirus.Behaviors;
using KB.ImageUploader.Antivirus.Interfaces;
using KB.ImageUploader.Antivirus.Models;
using KB.ImageUploader.Antivirus.Options;

namespace KB.ImageUploader.Antivirus.Tests;

public sealed class ImageAntivirusPipelineBehaviorTests
{
    [Fact]
    public async Task HandleAsync_ReturnsCurrent_WhenDisabled()
    {
        var scanner = new StubScanner();
        var behavior = new ImageAntivirusPipelineBehavior(scanner, global::Microsoft.Extensions.Options.Options.Create(new ImageAntivirusOptions
        {
            Enabled = false
        }));

        var current = CreateCurrentResult(TestVectors.CleanBytes);
        var result = await behavior.HandleAsync(current, new ImageUploadRequest());

        Assert.Same(current, result);
        Assert.False(scanner.Called);
    }

    [Fact]
    public async Task HandleAsync_Throws_WhenScannerDetectsMalware()
    {
        var scanner = new StubScanner
        {
            NextResult = ImageAntivirusScanResult.Infected(TestVectors.EicarSignature, 7)
        };

        var behavior = new ImageAntivirusPipelineBehavior(scanner, global::Microsoft.Extensions.Options.Options.Create(new ImageAntivirusOptions
        {
            Enabled = true
        }));

        var ex = await Assert.ThrowsAsync<ImageValidationException>(() =>
            behavior.HandleAsync(CreateCurrentResult(TestVectors.InfectedBytes), new ImageUploadRequest()));

        Assert.Contains("Malware signature detected", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(TestVectors.EicarSignature, ex.Errors[0], StringComparison.OrdinalIgnoreCase);
    }

    private static ImageProcessResult CreateCurrentResult(byte[] bytes)
    {
        return new ImageProcessResult
        {
            Bytes = bytes,
            FileName = "sample.bin",
            Extension = ".bin",
            ContentType = "application/octet-stream"
        };
    }

    private sealed class StubScanner : IImageAntivirusScanner
    {
        public bool Called { get; private set; }
        public ImageAntivirusScanResult? NextResult { get; set; }

        public Task<ImageAntivirusScanResult> ScanAsync(byte[] bytes, CancellationToken cancellationToken = default)
        {
            Called = true;
            return Task.FromResult(NextResult ?? ImageAntivirusScanResult.Clean());
        }
    }
}
