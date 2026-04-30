using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Antivirus.Behaviors;
using KB.ImageUploader.Antivirus.Extensions;
using KB.ImageUploader.Antivirus.Interfaces;
using KB.ImageUploader.Antivirus.Options;
using KB.ImageUploader.Antivirus.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Antivirus.Tests;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddKBImageUploaderAntivirus_RegistersServices()
    {
        var services = new ServiceCollection();
        services.AddKBImageUploaderAntivirus(options =>
        {
            options.Enabled = true;
            options.Signatures = [TestVectors.EicarSignature];
        });

        using var provider = services.BuildServiceProvider();

        Assert.IsType<DefaultImageAntivirusScanner>(provider.GetRequiredService<IImageAntivirusScanner>());
        Assert.IsType<ImageAntivirusPipelineBehavior>(provider.GetRequiredService<IImagePipelineBehavior>());
    }

    [Fact]
    public void AddKBImageUploaderAntivirus_BindsOptionsFromConfiguration()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["KB:ImageUploader:Antivirus:Enabled"] = "true",
                ["KB:ImageUploader:Antivirus:Mode"] = "ExternalCommand",
                ["KB:ImageUploader:Antivirus:CommandPath"] = "powershell.exe",
                ["KB:ImageUploader:Antivirus:ArgumentsFormat"] = "-NoProfile -Command \"exit 0\"",
                ["KB:ImageUploader:Antivirus:TimeoutInSeconds"] = "15"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddKBImageUploaderAntivirus(configuration);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<ImageAntivirusOptions>>().Value;

        Assert.True(options.Enabled);
        Assert.Equal(ImageAntivirusScannerMode.ExternalCommand, options.Mode);
        Assert.Equal("powershell.exe", options.CommandPath);
        Assert.Equal("-NoProfile -Command \"exit 0\"", options.ArgumentsFormat);
        Assert.Equal(15, options.TimeoutInSeconds);
        Assert.IsType<ExternalProcessImageAntivirusScanner>(provider.GetRequiredService<IImageAntivirusScanner>());
    }
}
