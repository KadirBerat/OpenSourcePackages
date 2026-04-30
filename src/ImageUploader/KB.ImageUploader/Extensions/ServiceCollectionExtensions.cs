using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Base64;
using KB.ImageUploader.InputReaders;
using KB.ImageUploader.Metadata;
using KB.ImageUploader.Paths;
using KB.ImageUploader.Processing;
using KB.ImageUploader.Services;
using KB.ImageUploader.Storage;
using KB.ImageUploader.Validation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace KB.ImageUploader.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKBImageUploader(
        this IServiceCollection services,
        Action<ImageUploaderOptions>? configure = null)
    {
        return AddKBImageUploaderCore(services, configure);
    }

    public static IServiceCollection AddKBImageUploader(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = "KB:ImageUploader",
        Action<ImageUploaderOptions>? configure = null)
    {
        services.AddOptions<ImageUploaderOptions>()
            .Bind(configuration.GetSection(sectionName));

        return AddKBImageUploaderCore(services, configure);
    }

    private static IServiceCollection AddKBImageUploaderCore(
        IServiceCollection services,
        Action<ImageUploaderOptions>? configure)
    {
        if (configure is not null)
            services.Configure(configure);
        else
            services.AddOptions<ImageUploaderOptions>();

        services.AddHttpClient(KBImageUploaderHttpClientNames.Default);

        services.TryAddScoped<IImageUploader, Services.ImageUploader>();
        services.TryAddScoped<IImageValidator, DefaultImageValidator>();
        services.TryAddScoped<IImageProcessor, ImageSharpImageProcessor>();
        services.TryAddScoped<IImagePathGenerator, DefaultImagePathGenerator>();
        services.TryAddScoped<IImageBase64Converter, DefaultImageBase64Converter>();
        services.TryAddScoped<IImageMetadataReader, ImageSharpMetadataReader>();

        services.TryAddEnumerable(ServiceDescriptor.Scoped<IImageInputReader, UrlImageInputReader>());
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IImageInputReader, Base64ImageInputReader>());
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IImageInputReader, StreamImageInputReader>());
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IImageInputReader, ByteArrayImageInputReader>());

        services.TryAddScoped<WebRootImageStorage>();
        services.TryAddScoped<AppDataImageStorage>();
        services.TryAddScoped<CustomPathImageStorage>();
        services.TryAddScoped<Base64ImageStorage>();
        services.TryAddScoped<NoneImageStorage>();

        services.TryAddScoped<IImageStorage>(sp =>
        {
            var storages = new IImageStorage[]
            {
                sp.GetRequiredService<WebRootImageStorage>(),
                sp.GetRequiredService<AppDataImageStorage>(),
                sp.GetRequiredService<CustomPathImageStorage>(),
                sp.GetRequiredService<Base64ImageStorage>(),
                sp.GetRequiredService<NoneImageStorage>()
            };

            return new CompositeImageStorage(storages);
        });

        return services;
    }
}
