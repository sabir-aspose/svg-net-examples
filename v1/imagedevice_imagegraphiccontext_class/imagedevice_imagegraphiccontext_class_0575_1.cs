using System;
using System.Drawing;                     // for Color, SolidBrush, Font
using Aspose.Svg;                         // core SVG API
using Aspose.Svg.Rendering.Image;         // ImageDevice and related types

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var document = new SvgDocument(@"sample.svg");

        // 2. Prepare rendering options – PNG output, 300 dpi
        var options = new ImageRenderingOptions
        {
            ImageFormat = ImageFormat.Png,
            Width = 800,
            Height = 600,
            Resolution = 300
        };

        // 3. Create the raster device (writes to a file)
        using var device = new ImageDevice(options, "output.png");

        // 4. Access the graphic context and change some defaults
        ImageDevice.ImageGraphicContext ctx = device.GraphicContext;
        ctx.FillBrush   = new SolidBrush(Color.LightBlue);   // fill all shapes with light‑blue
        ctx.Font        = new Font("Arial", FontStyle.Regular);
        ctx.FontSize    = 24;                               // 24 pt for any text
        ctx.CharacterSpacing = 1.5f;                       // extra spacing

        // 5. Render the whole SVG using the modified context
        document.Render(device);
    }
}
