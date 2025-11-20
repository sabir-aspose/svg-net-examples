using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load the SVG document
        var svgDoc = new SVGDocument("input.svg");

        // Create rendering options and obtain the PageSetup object
        var renderOpts = new RenderingOptions();
        var pageSetup = renderOpts.PageSetup;

        // 1️⃣ Configure the first page (you could also set Width/Height on Page if needed)
        pageSetup.FirstPage = new Page();

        // 2️⃣ Configure left (odd) and right (even) pages in one call
        pageSetup.SetLeftRightPage(leftPage: new Page(), rightPage: new Page());

        // 3️⃣ (Optional) Change the priority of applying @page rules
        // pageSetup.AtPagePriority = AtPagePriority.Options; // uncomment if needed

        // Render the SVG to a PNG file
        using (var renderer = new Renderer(svgDoc, renderOpts))
        {
            renderer.Save("output.png");
        }

        Console.WriteLine("Rendering completed.");
    }
}
