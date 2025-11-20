using System;
using System.Drawing;                     // for Color
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;          // ImageRenderingOptions
using Aspose.Svg.Rendering.Device;         // ImageDevice

class Program
{
    static void Main()
    {
        // Load the SVG document
        var document = new SvgDocument("sample.svg");

        // Create and configure generic rendering options
        var renderOpts = new RenderingOptions
        {
            BackgroundColor = Color.White,          // fill background with white
            HorizontalResolution = 300,             // 300 dpi (default)
            VerticalResolution = 300
        };

        // Adjust CSS processing – use "Print" media type for media queries
        renderOpts.Css.MediaType = MediaType.Print;

        // Image‑specific options inherit RenderingOptions, so we can reuse the settings
        var imgOpts = new ImageRenderingOptions
        {
            BackgroundColor = renderOpts.BackgroundColor,
            HorizontalResolution = renderOpts.HorizontalResolution,
            VerticalResolution = renderOpts.VerticalResolution
        };

        // Render to PNG (default format) and save the result
        using (var device = new ImageDevice("output.png", imgOpts))
        {
            document.RenderTo(device);
        }

        Console.WriteLine("SVG rendered to output.png with custom rendering options.");
    }
}
