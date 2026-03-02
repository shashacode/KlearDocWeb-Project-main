namespace Agents.Interfaces;

public interface IImageUploadService
{
    Task<bool> UploadImageAsync(byte[] imageBytes, string containerName, string fileName);
    Task<byte[]?> GetUploadedImage(string containerName, string fileName);
}