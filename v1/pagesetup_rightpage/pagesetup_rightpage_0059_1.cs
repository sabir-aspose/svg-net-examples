using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var svgDoc = new SVGDocument("sample.svg");

        // Create rendering options
        var renderOpts = new RenderingOptions();

        // Configure left (odd) and right (even) pages
        var leftPage  = new Page { Width = 595, Height = 842 };   // A4 portrait
        var rightPage = new Page { Width = 842, Height = 595 };   // A4 landscape
        renderOpts.PageSetup.SetLeftRightPage(leftPage, rightPage);

        // Retrieve the even‑page configuration via RightPage
        Page evenPage = renderOpts.PageSetup.RightPage;

        Console.WriteLine($"Even page size: {evenPage.Width} x {evenPage.Height}");

        // Render the SVG (for demonstration we render only the first page)
        renderOpts.FirstPage = leftPage;               // optional: set first page
        renderOpts.Save(svgDoc, "output.pdf");
    }
}
