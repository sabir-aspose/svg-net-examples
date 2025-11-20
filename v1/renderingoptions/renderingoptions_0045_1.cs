using System;
using System.Drawing;                     // for Color
using Aspose.Svg;                         // core SVG API
using Aspose.Svg.Rendering.Image;        // ImageRenderingOptions & ImageDevice

class Program
{
    static void Main()
    {
        // 1️⃣ Load the SVG document
        var svgDoc = new SVGDocument("sample.svg");

        // 2️⃣ Create rendering options (inherits from RenderingOptions)
        var options = new ImageRenderingOptions
        {
            BackgroundColor = Color.LightGray,   // fill background
            HorizontalResolution = 150,          // 150 dpi
            VerticalResolution = 150
        };

        // 3️⃣ Change a CSS option – use "Screen" media type instead of default "Print"
        options.Css.MediaType = MediaType.Screen;

        // 4️⃣ Render to a PNG file
        using (var device = new ImageDevice("output.png", options))
        {
            device.Render(svgDoc);
        }

        Console.WriteLine("SVG rendered to output.png with custom RenderingOptions.");
    }
}
