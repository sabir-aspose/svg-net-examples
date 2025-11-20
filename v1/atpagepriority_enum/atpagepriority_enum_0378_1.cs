using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // for ImageSaveOptions (PDF, PNG, …)

class Program
{
    static void Main()
    {
        // Load an SVG document
        var document = new SVGDocument("input.svg");

        // Prepare rendering options
        var options = new ImageSaveOptions(SaveFormat.Pdf);

        // -------------------------------------------------
        // Choose which page‑size source should win:
        //   OptionsPriority – our PageSetup values win
        //   CssPriority     – @page rules in CSS win
        // -------------------------------------------------
        options.AtPagePriority = AtPagePriority.OptionsPriority;

        // (optional) set a page size that will be used
        // when OptionsPriority is selected
        options.PageSetup.Width  = 595;   // A4 width in points
        options.PageSetup.Height = 842;   // A4 height in points

        // Render the SVG to PDF
        document.RenderToFile("output.pdf", options);

        Console.WriteLine("PDF created – AtPagePriority = " + options.AtPagePriority);
    }
}
