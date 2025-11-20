using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // for ImageDevice

class Program
{
    static void Main()
    {
        // Load an SVG document
        var svg = new SvgDocument("sample.svg");

        // Create an image rendering device (PNG output)
        using (var device = new ImageDevice("output.png"))
        {
            // Tell the renderer we are rendering for PRINT media
            device.PageSetup.MediaType = MediaType.Print;

            // Render the SVG onto the device
            device.Render(svg);
        }

        Console.WriteLine("SVG rendered as PNG using MediaType.Print");
    }
}
