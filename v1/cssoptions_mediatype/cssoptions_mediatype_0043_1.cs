using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // for ImageDevice
using Aspose.Svg.Rendering.Image.Options; // for ImageSaveOptions

class Program
{
    static void Main()
    {
        // Load an SVG that contains a media‑query, e.g. @media screen { … }
        var document = new SVGDocument("input.svg");

        // Create CSS rendering options and force the media type to Screen
        var cssOptions = new CssOptions
        {
            MediaType = MediaType.Screen   // overrides the default Print
        };

        // Render the SVG to a PNG using the specified CssOptions
        var device = new ImageDevice("output.png", new ImageSaveOptions()
        {
            CssOptions = cssOptions
        });

        document.Render(device);
        device.Close();

        Console.WriteLine("Rendered with MediaType = Screen.");
    }
}
