using KB.ImageUploader.Antivirus.Options;
using KB.ImageUploader.Antivirus.Services;

namespace KB.ImageUploader.Antivirus.Tests;

public sealed class DefaultImageAntivirusScannerTests
{
    [Fact]
    public async Task ScanAsync_ReturnsClean_ForSafeBytes()
    {
        var scanner = new DefaultImageAntivirusScanner(global::Microsoft.Extensions.Options.Options.Create(new ImageAntivirusOptions
        {
            Enabled = true
        }));

        var result = await scanner.ScanAsync(TestVectors.CleanBytes);

        Assert.True(result.IsClean);
        Assert.False(result.IsInfected);
        Assert.Null(result.Signature);
    }

    [Fact]
    public async Task ScanAsync_Detects_EicarSignature()
    {
        var scanner = new DefaultImageAntivirusScanner(global::Microsoft.Extensions.Options.Options.Create(new ImageAntivirusOptions
        {
            Enabled = true,
            Signatures = [TestVectors.EicarSignature]
        }));

        var result = await scanner.ScanAsync(TestVectors.InfectedBytes);

        Assert.False(result.IsClean);
        Assert.True(result.IsInfected);
        Assert.Equal(TestVectors.EicarSignature, result.Signature);
        Assert.True(result.MatchIndex >= 0);
    }
}
