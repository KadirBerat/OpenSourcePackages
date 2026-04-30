using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Compression.Behaviors;
using KB.ImageUploader.Compression.Extensions;
using KB.ImageUploader.Compression.Services;
using Microsoft.Extensions.DependencyInjection;

namespace KB.ImageUploader.Compression.Tests;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddKBImageUploaderCompression_RegistersServices()
    {
        var services = new ServiceCollection();
        services.AddKBImageUploaderCompression();

        using var provider = services.BuildServiceProvider();

        Assert.IsType<ImageSharpImageCompressor>(provider.GetRequiredService<IImageCompressor>());
        Assert.IsType<ImageCompressionPipelineBehavior>(provider.GetRequiredService<IImagePipelineBehavior>());
    }
}
