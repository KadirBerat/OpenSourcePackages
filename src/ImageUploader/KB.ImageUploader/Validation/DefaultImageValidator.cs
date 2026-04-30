using KB.ImageUploader.Abstractions.Constants;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Internal;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.Validation;

public sealed class DefaultImageValidator : IImageValidator
{
    private readonly ImageUploaderOptions _options;

    public DefaultImageValidator(IOptions<ImageUploaderOptions> options)
    {
        _options = options.Value;
    }

    public async Task<ImageValidationResult> ValidateAsync(
        ImageUploadInput input,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = ImageValidationResult.Success();
        var validation = _options.Validation;

        var length = input.Length;
        if (!length.HasValue && input.Stream.CanSeek)
            length = input.Stream.Length - input.Stream.Position;

        if (!validation.AllowEmptyFile && (!length.HasValue || length.Value <= 0))
            result.Errors.Add("Image file is empty.");

        if (length.HasValue && length.Value > validation.MaxFileSizeInBytes)
            result.Errors.Add($"Image size exceeds the allowed limit of {validation.MaxFileSizeInBytes} bytes.");

        var extension = ImageFormatMapper.NormalizeExtension(Path.GetExtension(input.FileName));

        if (validation.ValidateFileExtension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                result.Errors.Add("Image file extension is required.");
            }
            else if (!validation.AllowedExtensions.Any(x => string.Equals(ImageFormatMapper.NormalizeExtension(x), extension, StringComparison.OrdinalIgnoreCase)))
            {
                result.Errors.Add($"Image file extension '{extension}' is not allowed.");
            }

            if (!validation.AllowSvg && string.Equals(extension, ImageFileExtensions.Svg, StringComparison.OrdinalIgnoreCase))
                result.Errors.Add("SVG upload is not allowed.");
        }

        var contentType = ImageFormatMapper.NormalizeContentType(input.ContentType);

        if (validation.ValidateContentType)
        {
            if (string.IsNullOrWhiteSpace(contentType))
            {
                result.Errors.Add("Image content type is required.");
            }
            else if (!validation.AllowedContentTypes.Any(x => string.Equals(ImageFormatMapper.NormalizeContentType(x), contentType, StringComparison.OrdinalIgnoreCase)))
            {
                result.Errors.Add($"Image content type '{contentType}' is not allowed.");
            }

            if (!validation.AllowSvg && string.Equals(contentType, ImageContentTypes.Svg, StringComparison.OrdinalIgnoreCase))
                result.Errors.Add("SVG upload is not allowed.");
        }

        if (validation.ValidateMagicBytes)
        {
            var detectedContentType = await DetectContentTypeAsync(input.Stream, cancellationToken);

            if (detectedContentType is null)
            {
                result.Errors.Add("Image file signature could not be detected.");
            }
            else if (validation.ValidateContentType && !string.IsNullOrWhiteSpace(contentType) &&
                     !string.Equals(contentType, detectedContentType, StringComparison.OrdinalIgnoreCase))
            {
                var extensionContentType = ImageFormatMapper.GetContentTypeFromExtension(extension);

                if (!string.Equals(extensionContentType, detectedContentType, StringComparison.OrdinalIgnoreCase))
                    result.Errors.Add($"Image content type does not match file signature. Detected: {detectedContentType}.");
            }
        }

        return result;
    }

    private static async Task<string?> DetectContentTypeAsync(Stream stream, CancellationToken cancellationToken)
    {
        var buffer = new byte[16];
        long? originalPosition = null;

        if (stream.CanSeek)
        {
            originalPosition = stream.Position;
            stream.Position = 0;
        }

        var read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken);

        if (originalPosition.HasValue)
            stream.Position = originalPosition.Value;

        if (read <= 0)
            return null;

        return ImageFormatMapper.DetectContentTypeFromMagicBytes(buffer[..read]);
    }
}
