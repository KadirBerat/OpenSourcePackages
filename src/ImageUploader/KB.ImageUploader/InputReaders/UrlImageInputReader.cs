using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using KB.ImageUploader.Abstractions.Options;
using KB.ImageUploader.Internal;
using KB.ImageUploader.Services;
using Microsoft.Extensions.Options;

namespace KB.ImageUploader.InputReaders;

public sealed class UrlImageInputReader : IImageInputReader
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ImageUploaderOptions _options;

    public UrlImageInputReader(
        IHttpClientFactory httpClientFactory,
        IOptions<ImageUploaderOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public bool CanRead(ImageInputType inputType) => inputType == ImageInputType.Url;

    public async Task<ImageUploadInput> ReadAsync(
        ImageUploadSource source,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(source.Url))
            throw new ImageUploadException("Image URL is required.");

        if (!Uri.TryCreate(source.Url, UriKind.Absolute, out var uri))
            throw new ImageUploadException("Image URL is not valid.");

        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            throw new ImageUploadException("Only HTTP and HTTPS image URLs are supported.");

        await PrivateNetworkGuard.ThrowIfPrivateAddressAsync(uri, cancellationToken);

        var client = _httpClientFactory.CreateClient(KBImageUploaderHttpClientNames.Default);

        using var response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        var contentLength = response.Content.Headers.ContentLength;
        if (contentLength.HasValue && contentLength.Value > _options.Validation.MaxFileSizeInBytes)
            throw new ImageValidationException($"Image size exceeds the allowed limit of {_options.Validation.MaxFileSizeInBytes} bytes.");

        var contentType = response.Content.Headers.ContentType?.MediaType;
        var fileName = GetFileName(uri, contentType);

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var bytes = await StreamUtilities.ReadAllBytesWithLimitAsync(
            responseStream,
            _options.Validation.MaxFileSizeInBytes,
            cancellationToken);

        return new ImageUploadInput
        {
            Stream = new MemoryStream(bytes),
            FileName = fileName,
            ContentType = contentType,
            Length = bytes.LongLength,
            InputType = ImageInputType.Url,
            Source = source.Url
        };
    }

    private static string GetFileName(Uri uri, string? contentType)
    {
        var lastSegment = uri.Segments.LastOrDefault()?.Trim('/');
        var fileName = string.IsNullOrWhiteSpace(lastSegment)
            ? $"remote-image-{Guid.NewGuid():N}"
            : Uri.UnescapeDataString(lastSegment);

        if (string.IsNullOrWhiteSpace(Path.GetExtension(fileName)))
        {
            var extension = ImageFormatMapper.GetExtensionFromContentType(contentType) ?? ".img";
            fileName += extension;
        }

        return fileName;
    }
}
