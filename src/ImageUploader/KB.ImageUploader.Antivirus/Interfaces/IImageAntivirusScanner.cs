using KB.ImageUploader.Antivirus.Models;

namespace KB.ImageUploader.Antivirus.Interfaces;

public interface IImageAntivirusScanner
{
    Task<ImageAntivirusScanResult> ScanAsync(byte[] bytes, CancellationToken cancellationToken = default);
}
