using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;          // Page, Size, Margin
using Aspose.Svg.Loading;          // SvgDocument

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var doc = new SvgDocument("input.svg");

        // 2. Create a custom page (e.g., 800 × 600 px) with a 20 px margin
        var customPage = new Page(
            new Size(800, 600),               // page size
            new Margin(20, 20, 20, 20));      // left, top, right, bottom

        // 3. Prepare rendering options and assign the page to the first page
        var renderOpts = new RenderingOptions();
        renderOpts.PageSetup.FirstPage = customPage;   // use our page definition

        // 4. Render the SVG to a PNG file
        var renderer = new Renderer(renderOpts);
        renderer.Render(doc, "output.png");

        Console.WriteLine("Rendered with custom page size.");
    }
}
