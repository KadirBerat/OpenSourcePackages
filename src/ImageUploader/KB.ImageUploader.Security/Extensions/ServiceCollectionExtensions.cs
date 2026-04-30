using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Security.Behaviors;
using KB.ImageUploader.Security.Options;
using KB.ImageUploader.Security.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Security.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKBImageUploaderSecurity(
        this IServiceCollection services,
        Action<ImageUploaderSecurityOptions> configure)
    {
        services.Configure(configure);

        return AddSecurityServices(services);
    }

    public static IServiceCollection AddKBImageUploaderSecurity(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = "KB:ImageUploader:Security",
        Action<ImageUploaderSecurityOptions>? configure = null)
    {
        services.AddOptions<ImageUploaderSecurityOptions>()
            .Bind(configuration.GetSection(sectionName));

        if (configure is not null)
            services.Configure(configure);
        else
            services.AddOptions<ImageUploaderSecurityOptions>();

        return AddSecurityServices(services);
    }

    private static IServiceCollection AddSecurityServices(IServiceCollection services)
    {
        services.AddScoped<IImageEncryptor, AesGcmImageEncryptor>();
        services.AddScoped<IImageDecryptor, AesGcmImageDecryptor>();
        services.AddScoped<IImagePipelineBehavior, ImageEncryptionPipelineBehavior>();

        return services;
    }
}
