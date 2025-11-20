using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;          // ImageDevice and its graphic context
using Aspose.Svg.Drawing;                  // Brush, SolidBrush, Color

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svg = new SvgDocument("sample.svg");

        // 2. Create an ImageDevice that will render the SVG to a PNG stream
        using var outStream = new MemoryStream();
        var device = new ImageDevice(outStream);

        // 3. Render the original SVG (uses the default graphic context)
        device.Render(svg);

        // 4. Save the current graphic context on the stack
        device.SaveGraphicContext();

        // 5. Change a drawing parameter – e.g., fill colour for subsequent drawing
        device.GraphicContext.FillBrush = new SolidBrush(Color.Red);

        // 6. Render the same SVG again – this time paths will be filled red
        device.Render(svg);

        // 7. Restore the previous graphic context (the one saved at step 4)
        device.RestoreGraphicContext();

        // 8. Render once more – the fill colour returns to the original value
        device.Render(svg);

        // 9. Write the PNG data to a file (optional)
        File.WriteAllBytes("output.png", outStream.ToArray());

        Console.WriteLine("Rendering completed – output saved as output.png");
    }
}
