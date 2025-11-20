using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var document = new SvgDocument("sample.svg");

        // 2. Create page definitions for left and right pages
        var leftPage  = new Page();   // configuration for odd pages
        var rightPage = new Page();   // configuration for even pages

        // (optional) set any page properties here, e.g. size, margins, etc.
        // leftPage.Size = new SizeF(595, 842);   // A4 portrait
        // rightPage.Size = new SizeF(595, 842);  // same size for demo

        // 3. Prepare rendering options and assign the left/right pages
        var renderOptions = new RenderingOptions();
        renderOptions.PageSetup.SetLeftRightPage(leftPage, rightPage);

        // 4. Render the SVG to a multi‑page PDF (or any other format)
        var renderer = new Renderer(document, renderOptions);
        renderer.Save("output.pdf");

        Console.WriteLine("Rendered PDF with left/right page setup.");
    }
}
