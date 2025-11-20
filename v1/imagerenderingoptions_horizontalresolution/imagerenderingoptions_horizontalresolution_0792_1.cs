using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document (any valid SVG file)
        var svg = new SvgDocument("sample.svg");

        // 2. Create rendering options and change the horizontal DPI
        var imgOptions = new ImageRenderingOptions();          // default format = PNG
        imgOptions.HorizontalResolution = new Resolution(600, 600); // 600 dpi

        // (optional) change the output format – e.g. JPEG
        // imgOptions.Format = ImageFormat.Jpeg;

        // 3. Render the SVG to a raster file
        using (var device = new ImageDevice(imgOptions, "output.png"))
        {
            device.Render(svg);
        }
    }
}
