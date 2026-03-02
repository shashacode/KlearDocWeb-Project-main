using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Png;
using System.IO;

namespace Agents.Helpers;

public static class ImageHelper
{
    public static byte[] CropImage(byte[] imageBytes, int x, int y, int width, int height)
    {
        using var inputStream = new MemoryStream(imageBytes);
        using var image = Image.Load(inputStream);

        // Ensure the crop rectangle is within the bounds of the image
        x = Math.Max(x, 0);
        y = Math.Max(y, 0);
        width = Math.Min(width, image.Width - x);
        height = Math.Min(height, image.Height - y);

        image.Mutate(ctx => ctx.Crop(new Rectangle(x, y, width, height)));

        using var outputStream = new MemoryStream();
        image.Save(outputStream, new PngEncoder());
        return outputStream.ToArray();
    }
}
