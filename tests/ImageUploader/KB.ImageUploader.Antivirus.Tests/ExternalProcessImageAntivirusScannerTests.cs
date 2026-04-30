using KB.ImageUploader.Antivirus.Options;
using KB.ImageUploader.Antivirus.Services;

namespace KB.ImageUploader.Antivirus.Tests;

public sealed class ExternalProcessImageAntivirusScannerTests
{
    [Fact]
    public async Task ScanAsync_ReturnsClean_WhenExternalCommandExitsZero()
    {
        var tempRoot = CreateTempRoot();

        try
        {
            var scriptPath = CreateScannerScript(tempRoot);
            var scanner = new ExternalProcessImageAntivirusScanner(global::Microsoft.Extensions.Options.Options.Create(new ImageAntivirusOptions
            {
                Enabled = true,
                Mode = ImageAntivirusScannerMode.ExternalCommand,
                CommandPath = "powershell.exe",
                ArgumentsFormat = $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\" -Path \"{{path}}\"",
                CleanExitCodes = [0],
                InfectedExitCodes = [1]
            }));

            var result = await scanner.ScanAsync(TestVectors.CleanBytes);

            Assert.True(result.IsClean);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, recursive: true);
        }
    }

    [Fact]
    public async Task ScanAsync_ReturnsInfected_WhenExternalCommandExitsOne()
    {
        var tempRoot = CreateTempRoot();

        try
        {
            var scriptPath = CreateScannerScript(tempRoot);
            var scanner = new ExternalProcessImageAntivirusScanner(global::Microsoft.Extensions.Options.Options.Create(new ImageAntivirusOptions
            {
                Enabled = true,
                Mode = ImageAntivirusScannerMode.ExternalCommand,
                CommandPath = "powershell.exe",
                ArgumentsFormat = $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\" -Path \"{{path}}\"",
                CleanExitCodes = [0],
                InfectedExitCodes = [1]
            }));

            var result = await scanner.ScanAsync(TestVectors.InfectedBytes);

            Assert.False(result.IsClean);
            Assert.Equal("script-detected-threat", result.Signature);
            Assert.Equal(1, result.MatchIndex);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, recursive: true);
        }
    }

    [Fact]
    public async Task ScanAsync_Throws_WhenExternalCommandTimesOut()
    {
        var tempRoot = CreateTempRoot();

        try
        {
            var scriptPath = CreateSlowScannerScript(tempRoot);
            var scanner = new ExternalProcessImageAntivirusScanner(global::Microsoft.Extensions.Options.Options.Create(new ImageAntivirusOptions
            {
                Enabled = true,
                Mode = ImageAntivirusScannerMode.ExternalCommand,
                CommandPath = "powershell.exe",
                ArgumentsFormat = $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\" -Path \"{{path}}\"",
                TimeoutInSeconds = 1,
                CleanExitCodes = [0],
                InfectedExitCodes = [1]
            }));

            var ex = await Assert.ThrowsAsync<KB.ImageUploader.Abstractions.Exceptions.ImageProcessingException>(() =>
                scanner.ScanAsync(TestVectors.CleanBytes));

            Assert.Contains("timed out", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, recursive: true);
        }
    }

    private static string CreateTempRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "KB.ImageUploader.Antivirus.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static string CreateScannerScript(string tempRoot)
    {
        var scriptPath = Path.Combine(tempRoot, "scan.ps1");
        File.WriteAllText(scriptPath, """
param(
    [Parameter(Mandatory=$true)]
    [string]$Path
)

$content = Get-Content -LiteralPath $Path -Raw
if ($content -match 'EICAR-STANDARD-ANTIVIRUS-TEST-FILE') {
    Write-Output 'script-detected-threat'
    exit 1
}

Write-Output 'script-clean'
exit 0
""");

        return scriptPath;
    }

    private static string CreateSlowScannerScript(string tempRoot)
    {
        var scriptPath = Path.Combine(tempRoot, "slow-scan.ps1");
        File.WriteAllText(scriptPath, """
param(
    [Parameter(Mandatory=$true)]
    [string]$Path
)

Start-Sleep -Seconds 5
Write-Output 'script-clean'
exit 0
""");

        return scriptPath;
    }
}
