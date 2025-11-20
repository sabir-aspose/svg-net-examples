using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Load any image (PNG, JPEG, …) into a byte array.
        byte[] imgBytes = File.ReadAllBytes("sample.png");

        // 2. Obtain the drawing factory from the SVG rendering engine.
        IDrawingFactory factory = new SvgDrawingFactory();

        // 3. Create a texture brush that uses the image data.
        ITextureBrush texBrush = factory.CreateTextureBrush(imgBytes);

        // 4. Access the Image property – it returns the same byte array.
        byte[] brushImage = texBrush.Image;

        // 5. Show that the brush really holds the image data.
        Console.WriteLine($"Texture brush image size: {brushImage.Length} bytes");
    }
}
