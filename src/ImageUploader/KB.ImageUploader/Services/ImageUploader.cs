using KB.ImageUploader.Abstractions.Enums;
using KB.ImageUploader.Abstractions.Exceptions;
using KB.ImageUploader.Abstractions.Interfaces;
using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Services;

public sealed class ImageUploader : IImageUploader
{
    private readonly IImageValidator _validator;
    private readonly IImageProcessor _processor;
    private readonly IImageStorage _storage;
    private readonly IEnumerable<IImagePipelineBehavior> _behaviors;
    private readonly IEnumerable<IImageInputReader> _inputReaders;

    public ImageUploader(
        IImageValidator validator,
        IImageProcessor processor,
        IImageStorage storage,
        IEnumerable<IImagePipelineBehavior> behaviors,
        IEnumerable<IImageInputReader> inputReaders)
    {
        _validator = validator;
        _processor = processor;
        _storage = storage;
        _behaviors = behaviors;
        _inputReaders = inputReaders;
    }

    public async Task<ImageUploadResult> UploadAsync(
        ImageUploadInput input,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            ResetStreamPositionIfPossible(input.Stream);

            var validation = await _validator.ValidateAsync(input, request, cancellationToken);

            if (!validation.IsValid)
                return ImageUploadResult.Fail(validation.Errors);

            ResetStreamPositionIfPossible(input.Stream);

            var processResult = await _processor.ProcessAsync(new ImageProcessContext
            {
                Input = input,
                Request = request
            }, cancellationToken);

            foreach (var behavior in _behaviors.OrderBy(x => x.Order))
            {
                processResult = await behavior.HandleAsync(processResult, request, cancellationToken);
            }

            var storageResult = await _storage.SaveAsync(new ImageStorageContext
            {
                Bytes = processResult.Bytes,
                Request = request,
                FileName = processResult.FileName,
                Extension = processResult.Extension,
                ContentType = processResult.ContentType,
                IsEncrypted = processResult.IsEncrypted,
                SecurityKeyId = processResult.SecurityKeyId,
                Width = processResult.Width,
                Height = processResult.Height
            }, cancellationToken);

            var shouldReturnBytes = request.ReturnBytes || request.StorageTarget == ImageStorageTarget.None;

            return ImageUploadResult.Ok(
                fileName: storageResult.FileName,
                originalFileName: input.FileName,
                extension: processResult.Extension,
                contentType: processResult.ContentType,
                relativePath: storageResult.RelativePath,
                physicalPath: storageResult.PhysicalPath,
                storageKey: storageResult.StorageKey,
                base64: storageResult.Base64,
                bytes: shouldReturnBytes ? processResult.Bytes : null,
                sizeInBytes: processResult.SizeInBytes,
                width: processResult.Width,
                height: processResult.Height,
                isEncrypted: storageResult.IsEncrypted || processResult.IsEncrypted,
                securityKeyId: storageResult.SecurityKeyId ?? processResult.SecurityKeyId);
        }
        catch (ImageValidationException exception)
        {
            return ImageUploadResult.Fail(exception.Errors.Count > 0 ? exception.Errors : new[] { exception.Message });
        }
        catch (ImageUploadException exception)
        {
            return ImageUploadResult.Fail(exception.Message);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            return ImageUploadResult.Fail(exception.Message);
        }
    }

    public async Task<ImageUploadResult> UploadFromUrlAsync(
        string url,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        var reader = GetReader(ImageInputType.Url);

        var input = await reader.ReadAsync(new ImageUploadSource
        {
            InputType = ImageInputType.Url,
            Url = url,
            Source = url
        }, cancellationToken);

        await using (input.Stream)
        {
            return await UploadAsync(input, request, cancellationToken);
        }
    }

    public async Task<ImageUploadResult> UploadFromBase64Async(
        string base64,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        var reader = GetReader(ImageInputType.Base64);

        var input = await reader.ReadAsync(new ImageUploadSource
        {
            InputType = ImageInputType.Base64,
            Base64 = base64,
            Source = "base64"
        }, cancellationToken);

        await using (input.Stream)
        {
            return await UploadAsync(input, request, cancellationToken);
        }
    }

    private IImageInputReader GetReader(ImageInputType inputType)
    {
        return _inputReaders.FirstOrDefault(x => x.CanRead(inputType))
               ?? throw new ImageUploadException($"No image input reader was registered for input type '{inputType}'.");
    }

    private static void ResetStreamPositionIfPossible(Stream stream)
    {
        if (stream.CanSeek)
            stream.Position = 0;
    }
}
