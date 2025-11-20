using System;
using System.Drawing;                     // RectangleF
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;          // ImageDevice, ImageRenderingOptions
using Aspose.Svg.Rendering;                // WebImageFormat

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Create an ImageDevice that will render to a PNG file
        using var device = new ImageDevice("output.png");

        // 3. Render the SVG onto the device
        device.Render(svgDoc);

        // 4. Load a raster image that we want to draw on top of the SVG
        byte[] imgBytes = File.ReadAllBytes("logo.png");   // PNG image

        // 5. Define where the image should appear (x, y, width, height)
        var rect = new RectangleF(50, 30, 120, 80);

        // 6. Draw the image onto the device
        device.DrawImage(imgBytes, WebImageFormat.Png, rect);

        // 7. Finish the document (flushes everything to the file)
        device.EndDocument();

        Console.WriteLine("Rendered SVG with embedded image saved to output.png");
    }
}
