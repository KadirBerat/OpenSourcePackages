using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Internal;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Paths;

public sealed class DefaultImagePathGenerator : IImagePathGenerator
{
    private readonly IWebHostEnvironment _environment;
    private readonly ImageUploaderOptions _options;

    public DefaultImagePathGenerator(
        IWebHostEnvironment environment,
        IOptions<ImageUploaderOptions> options)
    {
        _environment = environment;
        _options = options.Value;
    }

    public ImagePathResult GeneratePath(ImageStorageContext context)
    {
        return context.StorageTarget switch
        {
            ImageStorageTarget.WebRoot => GenerateWebRootPath(context),
            ImageStorageTarget.AppData => GenerateAppDataPath(context),
            ImageStorageTarget.CustomPath => GenerateCustomPath(context),
            _ => throw new ImageStorageException($"Path generation is not supported for storage target '{context.StorageTarget}'.")
        };
    }

    private ImagePathResult GenerateWebRootPath(ImageStorageContext context)
    {
        var webRootPath = _environment.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRootPath))
            webRootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");

        var fileName = EnsureFileNameHasExtension(context.FileName, context.Extension);
        var segments = BuildFolderSegments(_options.Storage.WebRootUploadFolder, context.Request.Folder);
        var physicalFolder = Path.Combine(new[] { webRootPath }.Concat(segments).ToArray());
        var physicalPath = Path.Combine(physicalFolder, fileName);

        var relativePath = "/" + string.Join('/', segments.Concat(new[] { fileName }));

        return new ImagePathResult
        {
            FileName = fileName,
            Folder = string.Join('/', segments),
            RelativePath = relativePath,
            PhysicalPath = physicalPath,
            StorageKey = string.Join('/', segments.Concat(new[] { fileName }))
        };
    }

    private ImagePathResult GenerateAppDataPath(ImageStorageContext context)
    {
        var fileName = EnsureFileNameHasExtension(context.FileName, context.Extension);
        var segments = BuildFolderSegments(_options.Storage.AppDataFolderName, context.Request.Folder);
        var physicalFolder = Path.Combine(new[] { _environment.ContentRootPath }.Concat(segments).ToArray());
        var physicalPath = Path.Combine(physicalFolder, fileName);

        return new ImagePathResult
        {
            FileName = fileName,
            Folder = string.Join('/', segments),
            PhysicalPath = physicalPath,
            StorageKey = string.Join('/', segments.Concat(new[] { fileName }))
        };
    }

    private ImagePathResult GenerateCustomPath(ImageStorageContext context)
    {
        if (string.IsNullOrWhiteSpace(_options.Storage.CustomRootPath))
            throw new ImageStorageException("CustomRootPath must be configured for CustomPath storage target.");

        var fileName = EnsureFileNameHasExtension(context.FileName, context.Extension);
        var segments = BuildFolderSegments(null, context.Request.Folder);
        var physicalFolder = segments.Count == 0
            ? _options.Storage.CustomRootPath!
            : Path.Combine(new[] { _options.Storage.CustomRootPath! }.Concat(segments).ToArray());

        var physicalPath = Path.Combine(physicalFolder, fileName);

        return new ImagePathResult
        {
            FileName = fileName,
            Folder = string.Join('/', segments),
            PhysicalPath = physicalPath,
            StorageKey = string.Join('/', segments.Concat(new[] { fileName }))
        };
    }

    private IReadOnlyList<string> BuildFolderSegments(string? rootFolder, string? requestFolder)
    {
        var segments = new List<string>();

        if (!string.IsNullOrWhiteSpace(rootFolder))
            segments.AddRange(FileNameSanitizer.SanitizeFolderSegments(rootFolder));

        segments.AddRange(FileNameSanitizer.SanitizeFolderSegments(requestFolder));

        if (_options.Storage.UseDateFolders)
        {
            var dateFolder = DateTimeOffset.UtcNow.ToString(_options.Storage.DateFolderFormat);
            segments.AddRange(FileNameSanitizer.SanitizeFolderSegments(dateFolder));
        }

        return segments;
    }

    private static string EnsureFileNameHasExtension(string fileName, string extension)
    {
        extension = ImageFormatMapper.NormalizeExtension(extension) ?? ".img";
        var sanitizedBaseName = FileNameSanitizer.SanitizeFileNameWithoutExtension(fileName);
        return $"{sanitizedBaseName}{extension}";
    }
}
