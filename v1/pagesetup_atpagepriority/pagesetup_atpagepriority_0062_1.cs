using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an @page rule
        var document = new SVGDocument("input.svg");

        // Create rendering options and get its PageSetup object
        var renderOpts = new RenderingOptions();
        renderOpts.PageSetup.AnyPage = new Page
        {
            // Example: force A4 size regardless of the SVG @page rule
            Width = 595,   // points (≈210 mm)
            Height = 842   // points (≈297 mm)
        };

        // Choose which declaration wins
        renderOpts.PageSetup.AtPagePriority = AtPagePriority.CssPriority;
        // ^ use CssPriority if you want the SVG @page rule to win
        // renderOpts.PageSetup.AtPagePriority = AtPagePriority.OptionsPriority; // default

        // Render to PNG (any supported format works)
        var renderer = new Renderer(renderOpts);
        renderer.Render(document, "output.png");

        Console.WriteLine("Rendered with AtPagePriority = " + renderOpts.PageSetup.AtPagePriority);
    }
}
