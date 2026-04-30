using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Compression.Behaviors;
using KB.ImageUploader.Compression.Services;
using Microsoft.Extensions.DependencyInjection;

namespace KB.ImageUploader.Compression.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKBImageUploaderCompression(this IServiceCollection services)
    {
        services.AddScoped<IImageCompressor, ImageSharpImageCompressor>();
        services.AddScoped<IImagePipelineBehavior, ImageCompressionPipelineBehavior>();

        return services;
    }
}
