using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;   // ImageRenderingOptions lives here

class Program
{
    static void Main()
    {
        // Load an SVG document
        var svg = new SvgDocument("input.svg");

        // Create rendering options for raster output
        var renderOpts = new ImageRenderingOptions();

        // Set a higher vertical resolution (e.g., 600 dpi)
        // Resolution takes horizontal and vertical DPI values.
        renderOpts.VerticalResolution = new Resolution(600, 600);

        // Optional: change page size or background colour if needed
        // renderOpts.PageSetup.PageWidth  = 1024;
        // renderOpts.PageSetup.PageHeight = 768;
        // renderOpts.BackgroundColor = System.Drawing.Color.White;

        // Render the SVG to a PNG file using the options above
        svg.RenderToFile("output.png", renderOpts);

        Console.WriteLine("SVG rendered with vertical resolution = 600 dpi.");
    }
}
