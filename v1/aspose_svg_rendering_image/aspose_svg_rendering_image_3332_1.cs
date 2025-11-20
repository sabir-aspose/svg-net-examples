using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load the SVG file
        var svgDoc = new SvgDocument("input.svg");

        // 2. Define rendering options – PNG (default) with a white background
        var imgOptions = new ImageRenderingOptions
        {
            BackgroundColor = System.Drawing.Color.White   // optional
        };

        // 3. Create an ImageDevice that will write the bitmap to a file
        using var device = new ImageDevice(imgOptions, "output.png");

        // 4. Render the SVG onto the ImageDevice
        using var renderer = new Renderer();
        renderer.Render(svgDoc, device);
    }
}
