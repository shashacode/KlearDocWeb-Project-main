using Agents.Interfaces;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;

namespace Agents.Services;

public class ImageUploadService(IConfiguration configuration) : IImageUploadService
{
    private readonly BlobServiceClient _blobServiceClient = new(configuration["BlobConnectionString"]);

    public async Task<byte[]?> GetUploadedImage(string containerName, string fileName)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(fileName);

            if (await blobClient.ExistsAsync())
            {
                var downloadInfo = await blobClient.DownloadAsync();

                using (var memoryStream = new MemoryStream())
                {
                    await downloadInfo.Value.Content.CopyToAsync(memoryStream);
                    return memoryStream.ToArray();
                }
            }

            return null; // Or throw an exception if image must exist
        }
        catch (Exception ex)
        {
            // Optional: log the exception
            Console.WriteLine($"Download failed: {ex.Message}");
            return null;
        }
    }


    public async Task<bool> UploadImageAsync(byte[] imageBytes, string containerName, string fileName)
    {
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(); // Optional: ensure container exists

            var blobClient = containerClient.GetBlobClient(fileName);

            using var stream = new MemoryStream(imageBytes);
            await blobClient.UploadAsync(stream, overwrite: true);
            await stream.DisposeAsync();
            return true;
        }
        catch (Exception ex)
        {
            // Optional: log or handle the exception
            Console.WriteLine($"Upload failed: {ex.Message}");
            return false;
        }
    }

}