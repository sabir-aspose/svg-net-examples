using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svg = new SvgDocument("sample.svg");

        // 2. Create rendering options – PNG is the default format
        var options = new ImageRenderingOptions();

        // 3. Set a custom vertical resolution (e.g., 600 dpi)
        //    HorizontalResolution can be set independently if needed.
        options.VerticalResolution = new Resolution(600, 600); // 600 dpi vertical, 600 dpi horizontal

        // 4. Render the SVG to a raster image using ImageDevice
        using (var device = new ImageDevice(options))
        {
            device.Render(svg);
            device.Save("output.png");   // PNG file written with 600 dpi vertical resolution
        }
    }
}
