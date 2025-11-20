using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;   // ImageDevice, ImageRenderingOptions, ImageFormat

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Create rendering options and choose the output format (e.g., JPEG)
        var renderOpts = new ImageRenderingOptions
        {
            Format = ImageFormat.Jpeg   // ← the property we are demonstrating
        };

        // 3. Render the SVG to a file using ImageDevice
        using (var device = new ImageDevice(renderOpts, "sample.jpg"))
        {
            device.Render(svgDoc);
        }
    }
}
