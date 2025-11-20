using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var document = new SVGDocument("input.svg");

        // Create rendering options
        var options = new RenderingOptions();

        // Configure the default page that will be used for every page
        options.PageSetup.AnyPage = new Page
        {
            // Here you could set page‑specific properties such as size,
            // margins, etc. (the Page class provides those members).
        };

        // Render the SVG to a PNG file using the configured options
        var renderer = new Renderer(document, options);
        renderer.Save("output.png", MediaType.Png);

        Console.WriteLine("Rendered with AnyPage configuration.");
    }
}
