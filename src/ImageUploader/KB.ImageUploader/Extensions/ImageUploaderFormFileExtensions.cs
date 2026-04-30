using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;
using Microsoft.AspNetCore.Http;

namespace KB.ImageUploader.Extensions;

public static class ImageUploaderFormFileExtensions
{
    public static async Task<ImageUploadResult> UploadAsync(
        this IImageUploader uploader,
        IFormFile file,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(uploader);
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(request);

        await using var stream = file.OpenReadStream();

        var input = new ImageUploadInput
        {
            Stream = stream,
            FileName = file.FileName,
            ContentType = file.ContentType,
            Length = file.Length,
            InputType = ImageInputType.FormFile,
            Source = file.Name
        };

        return await uploader.UploadAsync(input, request, cancellationToken);
    }
}
