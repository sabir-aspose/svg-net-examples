using System;
using System.Drawing;                     // PointF
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;          // ImageDevice, ImageGraphicContext

class Program
{
    static void Main()
    {
        // 1. Create a raster device (200 × 100 px) and get its graphic context
        var device = new ImageDevice(200, 100);
        ImageGraphicContext gc = (ImageGraphicContext)device.GraphicContext;

        // 2. Set basic text properties
        gc.FontSize = 24;                     // 24 pt font size
        gc.Font = device.FontFactory.GetFont("Arial"); // default TrueType font

        // 3. Apply custom character spacing (e.g., 2 px between characters)
        gc.CharacterSpacing = 2.0f;

        // 4. Render the text at position (10, 50)
        gc.StrokeText("Aspose SVG", new PointF(10, 50));

        // 5. Write the raster image to disk
        device.Save("character-spacing.png");
        Console.WriteLine("Image saved as character-spacing.png");
    }
}
