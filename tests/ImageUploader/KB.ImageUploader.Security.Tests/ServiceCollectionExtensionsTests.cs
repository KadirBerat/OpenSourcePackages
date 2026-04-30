using System.Security.Cryptography;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Security.Behaviors;
using KB.ImageUploader.Security.Extensions;
using KB.ImageUploader.Security.Options;
using KB.ImageUploader.Security.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Security.Tests;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddKBImageUploaderSecurity_RegistersServices()
    {
        var services = new ServiceCollection();
        services.AddKBImageUploaderSecurity(options =>
        {
            options.Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        });

        using var provider = services.BuildServiceProvider();

        Assert.IsType<AesGcmImageEncryptor>(provider.GetRequiredService<IImageEncryptor>());
        Assert.IsType<AesGcmImageDecryptor>(provider.GetRequiredService<IImageDecryptor>());
        Assert.IsType<ImageEncryptionPipelineBehavior>(provider.GetRequiredService<IImagePipelineBehavior>());
    }

    [Fact]
    public async Task AddKBImageUploaderSecurity_BindsOptionsFromConfiguration()
    {
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["KB:ImageUploader:Security:Key"] = key,
                ["KB:ImageUploader:Security:KeyId"] = "cfg-v1",
                ["KB:ImageUploader:Security:Algorithm"] = "AES-256-GCM"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddKBImageUploaderSecurity(configuration);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<ImageUploaderSecurityOptions>>().Value;
        var encryptor = provider.GetRequiredService<IImageEncryptor>();

        var encrypted = await encryptor.EncryptAsync([1, 2, 3], new KB.ImageUploader.Abstractions.Options.ImageSecurityOptions
        {
            Enabled = true,
            Mode = KB.ImageUploader.Abstractions.Enums.ImageSecurityMode.Encrypt
        });

        Assert.Equal("cfg-v1", options.KeyId);
        Assert.Equal(key, options.Key);
        Assert.Equal("AES-256-GCM", options.Algorithm);
        Assert.True(encrypted.IsEncrypted);
    }
}
