using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load an image file into a byte[] (any PNG/JPG works)
        byte[] imgBytes = File.ReadAllBytes("texture.png");

        // 2. Obtain the drawing factory from the SVG document
        var doc = new SvgDocument();                     // empty document just to get the factory
        IDrawingFactory factory = doc.DrawingFactory;

        // 3. Create the texture brush from the image bytes
        ITextureBrush texBrush = factory.CreateTextureBrush(imgBytes);

        // (optional) inspect the image data stored in the brush
        Console.WriteLine($"Texture size: {texBrush.Image.Length} bytes");

        // 4. Create a simple rectangle shape and render it with the texture brush
        var ctx = new GraphicContext();
        ctx.FillBrush = texBrush;                        // use the texture for filling

        // draw a rectangle (200×100) – the brush will tile the image automatically
        ctx.FillRectangle(0, 0, 200, 100);

        // 5. Save the rendered bitmap to a file
        ctx.Save("output.png");
    }
}
