using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using System.Drawing;          // for Color

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var doc = new SvgDocument();
        doc.Load("input.svg");

        // 2. Create XpsSaveOptions and customise a few settings
        var xpsOptions = new XpsSaveOptions
        {
            // Fill every page with a light‑gray background (default is Transparent)
            BackgroundColor = Color.LightGray,

            // Increase internal raster resolution – useful when filters need more detail
            HorizontalResolution = 600,
            VerticalResolution   = 600
        };

        // 3. Save the document as XPS using the options above
        doc.Save("output.xps", xpsOptions);

        Console.WriteLine("SVG has been saved to XPS with custom options.");
    }
}
