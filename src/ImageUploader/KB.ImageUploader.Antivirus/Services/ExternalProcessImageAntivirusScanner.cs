using System.Diagnostics;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Antivirus.Interfaces;
using KB.ImageUploader.Antivirus.Models;
using KB.ImageUploader.Antivirus.Options;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Antivirus.Services;

public sealed class ExternalProcessImageAntivirusScanner : IImageAntivirusScanner
{
    private readonly ImageAntivirusOptions _options;

    public ExternalProcessImageAntivirusScanner(IOptions<ImageAntivirusOptions> options)
    {
        _options = options.Value;
    }

    public async Task<ImageAntivirusScanResult> ScanAsync(byte[] bytes, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        cancellationToken.ThrowIfCancellationRequested();

        if (!_options.Enabled)
            return ImageAntivirusScanResult.Clean();

        if (string.IsNullOrWhiteSpace(_options.CommandPath))
            throw new ImageProcessingException("CommandPath must be configured for ExternalCommand antivirus mode.");

        if (_options.TimeoutInSeconds <= 0)
            throw new ImageProcessingException("TimeoutInSeconds must be greater than zero for ExternalCommand antivirus mode.");

        var extension = string.IsNullOrWhiteSpace(_options.TemporaryFileExtension)
            ? ".scan"
            : (_options.TemporaryFileExtension!.StartsWith('.') ? _options.TemporaryFileExtension! : $".{_options.TemporaryFileExtension!}");

        var tempPath = Path.Combine(Path.GetTempPath(), $"kb-image-antivirus-{Guid.NewGuid():N}{extension}");

        try
        {
            await File.WriteAllBytesAsync(tempPath, bytes, cancellationToken);

            var arguments = (_options.ArgumentsFormat ?? "\"{path}\"")
                .Replace("{path}", tempPath, StringComparison.OrdinalIgnoreCase);

            var startInfo = new ProcessStartInfo
            {
                FileName = _options.CommandPath,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo)
                ?? throw new ImageProcessingException($"Failed to start antivirus command '{_options.CommandPath}'.");

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutInSeconds));

            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            try
            {
                await process.WaitForExitAsync(timeoutCts.Token);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                await TryKillProcessAsync(process);
                throw new ImageProcessingException(
                    $"Antivirus command '{_options.CommandPath}' timed out after {_options.TimeoutInSeconds} seconds.");
            }
            catch (OperationCanceledException)
            {
                await TryKillProcessAsync(process);
                throw;
            }

            var stdout = await outputTask;
            var stderr = await errorTask;
            var exitCode = process.ExitCode;

            if (_options.CleanExitCodes.Contains(exitCode))
                return ImageAntivirusScanResult.Clean();

            if (_options.InfectedExitCodes.Contains(exitCode))
                return ImageAntivirusScanResult.Infected(
                    string.IsNullOrWhiteSpace(stdout) ? _options.CommandPath : stdout.Trim(),
                    exitCode);

            throw new ImageProcessingException(
                $"Antivirus command '{_options.CommandPath}' failed with exit code {exitCode}. {stderr}".Trim());
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }

    private static async Task TryKillProcessAsync(Process process)
    {
        if (!process.HasExited)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
            }
            catch (PlatformNotSupportedException)
            {
                try
                {
                    process.Kill();
                }
                catch (InvalidOperationException)
                {
                }
            }
        }

        try
        {
            await process.WaitForExitAsync(CancellationToken.None);
        }
        catch
        {
        }
    }
}
