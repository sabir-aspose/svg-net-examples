using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains an <image> with fallback content.
        var svg = new SvgDocument("input.svg");

        // 2. Turn off the automatic display of fallback images.
        //    The SvgDocument exposes its user‑agent through the UserAgent property.
        svg.UserAgent.ShowImagePlaceholders = false;   // ← the property we are demonstrating

        // 3. Prepare rendering options (PNG in this case).
        var renderOpts = new ImageRenderingOptions(ImageFormat.Png);

        // 4. Create an ImageDevice that will write the raster output.
        using var device = new ImageDevice(renderOpts, "output.png");

        // 5. Render the SVG – the missing‑image placeholders will not be drawn.
        svg.Render(device);
    }
}
