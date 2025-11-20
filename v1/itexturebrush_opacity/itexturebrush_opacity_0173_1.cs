using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using System.Drawing;          // for RectangleF

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (or create a new one)
        var doc = new SVGDocument();

        // 2. Create a texture brush and assign an image (as a byte array)
        byte[] pngData = File.ReadAllBytes("texture.png");   // your image file
        ITextureBrush texBrush = doc.CreateTextureBrush(pngData);

        // 3. Set the opacity – 0.4 = 40 % opaque (60 % transparent)
        texBrush.Opacity = 0.4f;

        // 4. Optionally limit the part of the image that is used
        texBrush.ImageArea = new RectangleF(0, 0, 100, 100);

        // 5. Use the brush to fill a rectangle shape
        var rect = doc.CreateRectangle(50, 50, 200, 150);
        rect.Fill = texBrush;               // apply the texture brush

        // 6. Save the result
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with texture brush opacity = 0.4");
    }
}
