using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Steganography.Tests;

internal static class TestImages
{
    public static Image<Rgba32> WhiteImage(int width = 100, int height = 100)
    {
        var image = new Image<Rgba32>(width, height);

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            image[x, y] = new Rgba32(255, 255, 255);

        return image;
    }

    public static Image<Rgba32> ColoredImage(int width = 100, int height = 100)
    {
        var image = new Image<Rgba32>(width, height);

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            image[x, y] = new Rgba32((byte) (x * 7), (byte) (y * 13), (byte) (x + y));

        return image;
    }
}