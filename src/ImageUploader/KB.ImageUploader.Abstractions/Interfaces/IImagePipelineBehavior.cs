using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImagePipelineBehavior
{
    int Order { get; }

    Task<ImageProcessResult> HandleAsync(
        ImageProcessResult current,
        ImageUploadRequest request,
        CancellationToken cancellationToken = default);
}
