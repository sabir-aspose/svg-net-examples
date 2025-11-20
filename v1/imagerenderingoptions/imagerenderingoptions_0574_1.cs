using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;   // ImageDevice, ImageRenderingOptions, ImageFormat, Compression

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgDoc = new Document("input.svg");

        // 2. Configure rendering options
        var renderOpts = new ImageRenderingOptions(ImageFormat.Jpeg)   // output JPEG
        {
            BackgroundColor = System.Drawing.Color.White,            // opaque background
            UseAntialiasing = true,                                   // default, shown explicitly
            Compression = Compression.LZW                             // only relevant for TIFF, harmless here
        };

        // 3. Create an ImageDevice that writes to a file
        using (var device = new ImageDevice(renderOpts, "output.jpg"))
        {
            // 4. Render the SVG onto the device
            device.Render(svgDoc);
        }

        Console.WriteLine("SVG has been rasterised to output.jpg");
    }
}
