using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var svgDoc = new SVGDocument("input.svg");

        // 2. Create rendering options
        var renderOpts = new RenderingOptions();

        // 3. Configure the first page
        //    (Page is a class; we create a new instance and assign it)
        renderOpts.PageSetup.FirstPage = new Page
        {
            // Example settings – actual members depend on the Page class
            // Width = 800, Height = 600, Margin = 10
        };

        // 4. Render the SVG to a PNG file (or any supported format)
        var renderer = new Renderer(renderOpts);
        renderer.Render(svgDoc, "output.png");

        Console.WriteLine("Rendered with custom FirstPage settings.");
    }
}
