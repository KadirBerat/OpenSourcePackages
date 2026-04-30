using KB.ImageUploader.Abstractions.Constants;
using KB.ImageUploader.Abstractions.Enums;
using KBImageProcessingException = KB.ImageUploader.Abstractions.Exceptions.ImageProcessingException;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Compression.Internal;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;

namespace KB.ImageUploader.Compression.Services;

public sealed class ImageSharpImageCompressor : IImageCompressor
{
    public async Task<ImageProcessResult> CompressAsync(
        ImageProcessResult input,
        ImageCompressionOptions options,
        CancellationToken cancellationToken = default)
    {
        if (!options.Enabled)
            return input;

        if (input.Bytes.Length == 0)
            throw new KBImageProcessingException("Image bytes cannot be empty.");

        try
        {
            using var sourceStream = new MemoryStream(input.Bytes);
            using var image = await Image.LoadAsync(sourceStream, cancellationToken);

            if (options.RemoveMetadata)
            {
                image.Metadata.ExifProfile = null;
                image.Metadata.IptcProfile = null;
                image.Metadata.XmpProfile = null;
            }

            var outputFormat = options.OutputFormat == ImageOutputFormat.Original
                ? ImageCompressionFormatMapper.FromExtension(input.Extension)
                : options.OutputFormat;

            var outputExtension = ImageCompressionFormatMapper.GetExtension(outputFormat, input.Extension);
            var outputContentType = ImageCompressionFormatMapper.GetContentType(outputFormat, input.ContentType);
            var quality = Math.Clamp(options.Quality, 1, 100);

            await using var outputStream = new MemoryStream();

            switch (outputFormat)
            {
                case ImageOutputFormat.Jpeg:
                    await image.SaveAsJpegAsync(outputStream, new JpegEncoder
                    {
                        Quality = quality
                    }, cancellationToken);
                    break;

                case ImageOutputFormat.Png:
                    await image.SaveAsPngAsync(outputStream, new PngEncoder(), cancellationToken);
                    break;

                case ImageOutputFormat.Webp:
                    await image.SaveAsWebpAsync(outputStream, new WebpEncoder
                    {
                        Quality = quality
                    }, cancellationToken);
                    break;

                default:
                    // Fallback: JPEG. This avoids returning an unsupported/unknown format.
                    outputExtension = ImageFileExtensions.Jpg;
                    outputContentType = ImageContentTypes.Jpeg;
                    await image.SaveAsJpegAsync(outputStream, new JpegEncoder
                    {
                        Quality = quality
                    }, cancellationToken);
                    break;
            }

            var outputBytes = outputStream.ToArray();
            var fileName = Path.ChangeExtension(input.FileName, outputExtension);

            return new ImageProcessResult
            {
                Bytes = outputBytes,
                FileName = fileName,
                Extension = outputExtension,
                ContentType = outputContentType,
                Width = image.Width,
                Height = image.Height,
                Metadata = new ImageMetadata
                {
                    FileName = fileName,
                    Extension = outputExtension,
                    ContentType = outputContentType,
                    SizeInBytes = outputBytes.LongLength,
                    Width = image.Width,
                    Height = image.Height,
                    FormatName = outputFormat.ToString()
                },
                IsEncrypted = input.IsEncrypted,
                SecurityKeyId = input.SecurityKeyId
            };
        }
        catch (KBImageProcessingException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new KBImageProcessingException("Image compression failed.", ex);
        }
    }
}
