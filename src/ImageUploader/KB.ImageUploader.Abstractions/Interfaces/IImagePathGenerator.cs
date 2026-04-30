using KB.ImageUploader.Abstractions.Models;

namespace KB.ImageUploader.Abstractions.Interfaces;

public interface IImagePathGenerator
{
    ImagePathResult GeneratePath(ImageStorageContext context);
}
