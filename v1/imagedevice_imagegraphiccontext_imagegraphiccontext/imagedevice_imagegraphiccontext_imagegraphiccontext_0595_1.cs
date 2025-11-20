using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SVGDocument("input.svg");

        // 2. Prepare rendering options (PNG, 800×600)
        var imgOptions = new ImageRenderingOptions
        {
            ImageFormat = ImageFormat.Png,
            Width  = 800,
            Height = 600
        };

        // 3. Create an ImageDevice that will write the raster image to a file
        using (var device = new ImageDevice(imgOptions, "output.png"))
        {
            // 4. Get the ImageGraphicContext from the device
            ImageGraphicContext gc = (ImageGraphicContext)device.GraphicContext;

            // 5. Change some graphics parameters
            gc.FillBrush   = new SolidBrush(Color.Crimson); // fill shapes with red‑crimson
            gc.FontSize    = 24;                           // larger text
            gc.Font        = new Font("Arial", 24);        // optional font change

            // 6. (optional) Save the current state – you can restore it later with RestoreGraphicContext()
            gc.SaveGraphicContext();

            // 7. Render the SVG onto the device (the modified context is used automatically)
            svgDoc.Render(device);
        }
    }
}
