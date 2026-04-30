using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Antivirus.Behaviors;
using KB.ImageUploader.Antivirus.Interfaces;
using KB.ImageUploader.Antivirus.Options;
using KB.ImageUploader.Antivirus.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Antivirus.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKBImageUploaderAntivirus(
        this IServiceCollection services,
        Action<ImageAntivirusOptions>? configure = null)
    {
        if (configure is not null)
            services.Configure(configure);
        else
            services.AddOptions<ImageAntivirusOptions>();

        return AddAntivirusServices(services);
    }

    public static IServiceCollection AddKBImageUploaderAntivirus(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = "KB:ImageUploader:Antivirus",
        Action<ImageAntivirusOptions>? configure = null)
    {
        services.AddOptions<ImageAntivirusOptions>()
            .Bind(configuration.GetSection(sectionName));

        if (configure is not null)
            services.Configure(configure);
        else
            services.AddOptions<ImageAntivirusOptions>();

        return AddAntivirusServices(services);
    }

    private static IServiceCollection AddAntivirusServices(IServiceCollection services)
    {
        services.AddScoped<DefaultImageAntivirusScanner>();
        services.AddScoped<ExternalProcessImageAntivirusScanner>();
        services.AddScoped<IImageAntivirusScanner>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<ImageAntivirusOptions>>().Value;

            return options.Mode switch
            {
                ImageAntivirusScannerMode.ExternalCommand => sp.GetRequiredService<ExternalProcessImageAntivirusScanner>(),
                _ => sp.GetRequiredService<DefaultImageAntivirusScanner>()
            };
        });
        services.AddScoped<IImagePipelineBehavior, ImageAntivirusPipelineBehavior>();

        return services;
    }
}
