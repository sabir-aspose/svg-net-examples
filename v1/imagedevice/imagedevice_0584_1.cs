using System.Drawing;                     // for Color
using Aspose.Svg;                         // SVGDocument
using Aspose.Svg.Rendering.Image;         // ImageDevice, ImageRenderingOptions, ImageFormat

class Program
{
    static void Main()
    {
        // 1. Load the SVG you want to rasterise
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Define rendering options – PNG format, white background
        var renderOpts = new ImageRenderingOptions(ImageFormat.Png);
        renderOpts.BackgroundColor = Color.White;

        // 3. Create the device – output will be written to "sample.png"
        using var device = new ImageDevice(renderOpts, "sample.png");

        // 4. Render the SVG into the raster image
        device.Render(svgDoc);
    }
}
