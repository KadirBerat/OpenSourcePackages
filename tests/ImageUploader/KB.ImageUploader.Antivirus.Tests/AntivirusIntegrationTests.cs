using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Antivirus.Options;
using KB.ImageUploader.Antivirus.Extensions;
using KB.ImageUploader.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace KB.ImageUploader.Antivirus.Tests;

public sealed class AntivirusIntegrationTests
{
    [Fact]
    public async Task UploadAsync_Fails_WhenAntivirusFindsSignature()
    {
        var tempRoot = CreateTempRoot();

        try
        {
            var scriptPath = CreateScannerScript(tempRoot);
            using var provider = new ServiceCollection()
                .AddSingleton<IWebHostEnvironment>(new FakeWebHostEnvironment
                {
                    ContentRootPath = tempRoot,
                    WebRootPath = Path.Combine(tempRoot, "wwwroot")
                })
                .AddKBImageUploader()
                .AddKBImageUploaderAntivirus(options =>
                {
                    options.Enabled = true;
                    options.Mode = ImageAntivirusScannerMode.ExternalCommand;
                    options.CommandPath = "powershell.exe";
                    options.ArgumentsFormat = $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\" -Path \"{{path}}\"";
                    options.CleanExitCodes = [0];
                    options.InfectedExitCodes = [1];
                })
                .AddSingleton<IImageValidator, StubValidator>()
                .AddSingleton<IImageProcessor, StubProcessor>()
                .AddSingleton<IImageStorage, StubStorage>()
                .BuildServiceProvider();

            using var scope = provider.CreateScope();
            var uploader = scope.ServiceProvider.GetRequiredService<IImageUploader>();

            var result = await uploader.UploadAsync(
                new ImageUploadInput
                {
                    Stream = new MemoryStream(TestVectors.CleanBytes),
                    FileName = "sample.bin",
                    ContentType = "application/octet-stream",
                    Length = TestVectors.CleanBytes.Length
                },
                new ImageUploadRequest
                {
                    StorageTarget = ImageStorageTarget.None
                });

            Assert.False(result.Success);
            Assert.Contains("Malware signature detected", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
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

    private sealed class StubValidator : IImageValidator
    {
        public Task<ImageValidationResult> ValidateAsync(ImageUploadInput input, ImageUploadRequest request, CancellationToken cancellationToken = default)
            => Task.FromResult(ImageValidationResult.Success());
    }

    private sealed class StubProcessor : IImageProcessor
    {
        public Task<ImageProcessResult> ProcessAsync(ImageProcessContext context, CancellationToken cancellationToken = default)
            => Task.FromResult(new ImageProcessResult
            {
                Bytes = TestVectors.InfectedBytes,
                FileName = "sample.bin",
                Extension = ".bin",
                ContentType = "application/octet-stream"
            });
    }

    private sealed class StubStorage : IImageStorage
    {
        public ImageStorageTarget StorageTarget => ImageStorageTarget.None;

        public Task<ImageStorageResult> SaveAsync(ImageStorageContext context, CancellationToken cancellationToken = default)
            => Task.FromResult(new ImageStorageResult
            {
                FileName = context.FileName,
                StorageKey = context.FileName
            });
    }
}
