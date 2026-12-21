using FluentAssertions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Steganography.Tests;

public class ImageTests
{
    private static Image<Rgba32> CreateTestImage(int width = 100, int height = 100)
    {
        var image = new Image<Rgba32>(width, height);

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            image[x, y] = new Rgba32(255, 255, 255);

        return image;
    }

    [Fact]
    public void Encode_Decode_Return_Original_Message()
    {
        var image = CreateTestImage();
        const string secretMessage = "Ho! Ho! Ho! 🎅";

        var encoded = Image.EncodeMessage(image, secretMessage);

        Assert.Equal(secretMessage, Image.DecodeMessage(encoded));
    }
}

public class A_decoded_message
{
    private static Image<Rgba32> WhiteImage(int width = 100) => new(width, 100, new Rgba32(255, 255, 255));

    private static Image<Rgba32> ColoredImage()
    {
        var image = new Image<Rgba32>(100, 100);

        for (var y = 0; y < image.Height; y++)
        for (var x = 0; x < image.Width; x++)
            image[x, y] = new Rgba32((byte) (x * 7), (byte) (y * 13), (byte) (x + y));

        return image;
    }

    [Fact]
    public void Is_empty_when_nothing_was_hidden()
    {
        using var image = WhiteImage();
        using var encoded = Image.EncodeMessage(image, string.Empty);

        Image.DecodeMessage(encoded).Should().BeEmpty();
    }

    [Theory]
    [InlineData("A")]
    [InlineData("B")]
    public void Reveals_a_single_hidden_letter(string letter)
    {
        using var image = WhiteImage();
        using var encoded = Image.EncodeMessage(image, letter);

        Image.DecodeMessage(encoded).Should().Be(letter);
    }

    [Fact]
    public void Reveals_hidden_letters_in_their_order()
    {
        using var image = WhiteImage();
        using var encoded = Image.EncodeMessage(image, "Hi");

        Image.DecodeMessage(encoded).Should().Be("Hi");
    }

    [Fact]
    public void Continues_on_the_next_rows_of_pixels()
    {
        const string longMessage = "Merry Christmas from the North Pole!";

        using var image = WhiteImage();
        using var encoded = Image.EncodeMessage(image, longMessage);

        Image.DecodeMessage(encoded).Should().Be(longMessage);
    }

    [Fact]
    public void Is_found_in_an_image_narrower_than_the_length_header()
    {
        using var image = WhiteImage(width: 10);
        using var encoded = Image.EncodeMessage(image, "Hi");

        Image.DecodeMessage(encoded).Should().Be("Hi");
    }

    [Fact]
    public void Does_not_depend_on_the_colors_of_the_image()
    {
        const string longMessage = "Merry Christmas from the North Pole!";

        using var image = ColoredImage();
        using var encoded = Image.EncodeMessage(image, longMessage);

        Image.DecodeMessage(encoded).Should().Be(longMessage);
    }

    [Fact]
    public void Keeps_the_characters_written_on_several_bytes()
    {
        const string festiveMessage = "Joyeux Noël 🎄";

        using var image = WhiteImage();
        using var encoded = Image.EncodeMessage(image, festiveMessage);

        Image.DecodeMessage(encoded).Should().Be(festiveMessage);
    }

    [Fact]
    public async Task Reveals_the_message_hidden_in_the_snow_leopard_picture()
    {
        using var picture = await SixLabors.ImageSharp.Image.LoadAsync<Rgba32>(
            "panthere.png", TestContext.Current.CancellationToken);

        await Verify(Image.DecodeMessage(picture));
    }
}