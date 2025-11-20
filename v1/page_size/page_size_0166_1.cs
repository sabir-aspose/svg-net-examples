using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var document = new SvgDocument("input.svg");

        // Create a Page object and set a custom size (800 px × 600 px)
        var page = new Page
        {
            Size = new Size(800, 600)   // width, height in pixels
        };

        // Apply the page to the renderer via PageSetup
        var renderer = new SvgRenderer();
        renderer.PageSetup.FirstPage = page;   // use the page for the first (and only) page

        // Render the SVG to a PNG file using the custom page size
        renderer.Render(document, "output.png");

        Console.WriteLine("Rendered with page size: 800x600 px");
    }
}
