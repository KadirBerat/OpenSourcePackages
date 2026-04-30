using KB.ImageUploader.Abstractions.Constants;
using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Internal;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace KB.ImageUploader.Processing;

public sealed class ImageSharpImageProcessor : IImageProcessor
{
    private readonly ImageUploaderOptions _options;
    private readonly IImageMetadataReader _metadataReader;

    public ImageSharpImageProcessor(
        IOptions<ImageUploaderOptions> options,
        IImageMetadataReader metadataReader)
    {
        _options = options.Value;
        _metadataReader = metadataReader;
    }

    public async Task<ImageProcessResult> ProcessAsync(
        ImageProcessContext context,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);

        var input = context.Input;
        var request = context.Request;
        var originalExtension = ImageFormatMapper.NormalizeExtension(Path.GetExtension(input.FileName));
        var originalFileNameWithoutExtension = FileNameSanitizer.SanitizeFileNameWithoutExtension(input.FileName);

        if (request.ProcessMode == ImageProcessMode.Original && request.OutputFormat == ImageOutputFormat.Original)
        {
            var originalBytes = await StreamUtilities.ReadAllBytesAsync(input.Stream, cancellationToken);
            var metadata = await _metadataReader.ReadAsync(originalBytes, input.FileName, input.ContentType, cancellationToken);
            var originalContentType = input.ContentType
                              ?? metadata.ContentType
                              ?? ImageFormatMapper.GetContentTypeFromExtension(originalExtension)
                              ?? ImageContentTypes.OctetStream;

            var originalOutputExtension = originalExtension
                            ?? ImageFormatMapper.GetExtensionFromContentType(originalContentType)
                            ?? ".img";

            return new ImageProcessResult
            {
                Bytes = originalBytes,
                FileName = BuildProcessedFileName(request, originalFileNameWithoutExtension, originalOutputExtension),
                Extension = originalOutputExtension,
                ContentType = originalContentType,
                Width = metadata.Width,
                Height = metadata.Height,
                Metadata = metadata
            };
        }

        if (input.Stream.CanSeek)
            input.Stream.Position = 0;

        using var image = await Image.LoadAsync(input.Stream, cancellationToken);

        if (request.ProcessMode is ImageProcessMode.Resize or ImageProcessMode.ResizeCrop)
        {
            if (!request.Width.HasValue && !request.Height.HasValue)
                throw new KB.ImageUploader.Abstractions.Exceptions.ImageProcessingException("Width or height must be provided for resize operations.");

            var resizeOptions = new ResizeOptions
            {
                Size = new Size(request.Width ?? 0, request.Height ?? 0),
                Mode = request.ProcessMode == ImageProcessMode.ResizeCrop
                    ? SixLabors.ImageSharp.Processing.ResizeMode.Crop
                    : SixLabors.ImageSharp.Processing.ResizeMode.Max,
                Position = MapAnchorPosition(request.AnchorPosition)
            };

            image.Mutate(x => x.Resize(resizeOptions));
        }

        var outputFormat = ImageFormatMapper.ResolveOutputFormat(
            request.OutputFormat,
            _options.Processing.DefaultOutputFormat,
            originalExtension);

        var extension = ImageFormatMapper.GetExtensionFromOutputFormat(outputFormat, originalExtension);
        var contentType = ImageFormatMapper.GetContentTypeFromOutputFormat(outputFormat, input.ContentType, originalExtension);

        var bytes = await EncodeAsync(image, outputFormat, extension, cancellationToken);
        var metadataResult = await _metadataReader.ReadAsync(bytes, input.FileName, contentType, cancellationToken);

        return new ImageProcessResult
        {
            Bytes = bytes,
            FileName = BuildProcessedFileName(request, originalFileNameWithoutExtension, extension),
            Extension = extension,
            ContentType = contentType,
            Width = metadataResult.Width,
            Height = metadataResult.Height,
            Metadata = metadataResult
        };
    }

    private async Task<byte[]> EncodeAsync(
        Image image,
        ImageOutputFormat outputFormat,
        string extension,
        CancellationToken cancellationToken)
    {
        await using var memoryStream = new MemoryStream();

        var resolvedFormat = outputFormat == ImageOutputFormat.Original
            ? ImageFormatMapper.ResolveOutputFormat(outputFormat, _options.Processing.DefaultOutputFormat, extension)
            : outputFormat;

        switch (resolvedFormat)
        {
            case ImageOutputFormat.Jpeg:
                await image.SaveAsJpegAsync(memoryStream, new JpegEncoder
                {
                    Quality = _options.Processing.DefaultJpegQuality
                }, cancellationToken);
                break;

            case ImageOutputFormat.Png:
                await image.SaveAsPngAsync(memoryStream, new PngEncoder(), cancellationToken);
                break;

            case ImageOutputFormat.Webp:
                await image.SaveAsWebpAsync(memoryStream, new WebpEncoder
                {
                    Quality = _options.Processing.DefaultWebpQuality
                }, cancellationToken);
                break;

            default:
                await image.SaveAsWebpAsync(memoryStream, new WebpEncoder
                {
                    Quality = _options.Processing.DefaultWebpQuality
                }, cancellationToken);
                break;
        }

        return memoryStream.ToArray();
    }

    private static string BuildProcessedFileName(
        ImageUploadRequest request,
        string originalFileNameWithoutExtension,
        string extension)
    {
        var baseName = string.IsNullOrWhiteSpace(request.FileName)
            ? originalFileNameWithoutExtension
            : FileNameSanitizer.SanitizeFileNameWithoutExtension(request.FileName);

        if (request.GenerateUniqueFileName)
            baseName = $"{baseName}-{Guid.NewGuid():N}";

        extension = ImageFormatMapper.NormalizeExtension(extension) ?? ".img";
        return $"{baseName}{extension}";
    }

    private static AnchorPositionMode MapAnchorPosition(ImageAnchorPosition anchorPosition)
    {
        return anchorPosition switch
        {
            ImageAnchorPosition.Top => AnchorPositionMode.Top,
            ImageAnchorPosition.Bottom => AnchorPositionMode.Bottom,
            ImageAnchorPosition.Left => AnchorPositionMode.Left,
            ImageAnchorPosition.Right => AnchorPositionMode.Right,
            ImageAnchorPosition.TopLeft => AnchorPositionMode.TopLeft,
            ImageAnchorPosition.TopRight => AnchorPositionMode.TopRight,
            ImageAnchorPosition.BottomLeft => AnchorPositionMode.BottomLeft,
            ImageAnchorPosition.BottomRight => AnchorPositionMode.BottomRight,
            _ => AnchorPositionMode.Center
        };
    }
}
