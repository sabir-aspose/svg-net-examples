using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.PageSetup;   // contains Page, PageSetup, SizingType

class Program
{
    static void Main()
    {
        // Load an SVG document
        var svgDoc = new SVGDocument("input.svg");

        // Create rendering options
        var renderOpts = new RenderingOptions();

        // ---- configure the page set ----
        // 1. Page that will be used for every page (fallback)
        renderOpts.PageSetup.AnyPage = new Page();   // you can set Width/Height on Page if needed

        // 2. Special first‑page configuration
        renderOpts.PageSetup.FirstPage = new Page(); // e.g. different size or orientation

        // 3. Separate odd/even page definitions
        var leftPage  = new Page();   // odd pages
        var rightPage = new Page();   // even pages
        renderOpts.PageSetup.SetLeftRightPage(leftPage, rightPage);

        // 4. Choose how the SVG is fitted into the page
        renderOpts.PageSetup.Sizing = SizingType.FitToPage;

        // (optional) change the priority of @page CSS rules
        // renderOpts.PageSetup.AtPagePriority = AtPagePriority.CssFirst;

        // Render the SVG using the configured options
        var renderer = new Renderer(svgDoc, renderOpts);
        renderer.Save("output.pdf");   // PDF, PNG, etc. are chosen by file extension

        Console.WriteLine("Rendering completed.");
    }
}
