using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file.
        var svgDoc = new SvgDocument("input.svg");

        // 2. Create a concrete device that knows how to write pages.
        //    Here we use SvgDevice as an example (any device that derives from Device<TGraphicContext,TRenderingOptions> works).
        using (var device = new SvgDevice("output.png"))
        {
            // 3. Start the document (optional – many devices do this implicitly).
            device.BeginDocument();

            // 4. Start the first page.
            device.BeginPage();

            // 5. Render the SVG onto the current page.
            svgDoc.Render(device);

            // 6. **Finish the page** – this is the call you asked about.
            device.EndPage();   // Ends rendering of the current page.

            // 7. Close the document.
            device.EndDocument();
        }

        Console.WriteLine("SVG rendered and page closed successfully.");
    }
}
