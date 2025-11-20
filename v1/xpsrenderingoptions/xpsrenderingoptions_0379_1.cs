using System.Drawing;                     // for Color
using Aspose.Svg;
using Aspose.Svg.Saving;                  // XpsSaveOptions (inherits XpsRenderingOptions)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SVGDocument("input.svg");

        // 2. Create XpsSaveOptions and tweak rendering options
        var xpsOptions = new XpsSaveOptions
        {
            // Fill each page with a light‑gray background
            BackgroundColor = Color.LightGray,

            // Increase internal raster resolution (e.g., for high‑quality filters)
            HorizontalResolution = 600,
            VerticalResolution   = 600
        };

        // 3. Save the SVG as XPS using the configured options
        svgDoc.Save("output.xps", xpsOptions);

        System.Console.WriteLine("SVG has been converted to XPS with custom rendering options.");
    }
}
