using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG will do)
        var document = new SVGDocument("input.svg");

        // Create rendering options and obtain the PageSetup object
        var options = new RenderingOptions();
        PageSetup setup = options.PageSetup;

        // Define left (odd) and right (even) page configurations
        var leftPage  = new Page { Width = 800, Height = 600 }; // odd pages
        var rightPage = new Page { Width = 600, Height = 800 }; // even pages

        // Apply the left/right page settings
        setup.SetLeftRightPage(leftPage, rightPage);

        // Verify the left‑page configuration via the LeftPage property
        Console.WriteLine($"Left page size: {setup.LeftPage.Width}x{setup.LeftPage.Height}");

        // Render the SVG using the configured options
        var renderer = new Renderer(document, options);
        renderer.Save("output.png");
    }
}
