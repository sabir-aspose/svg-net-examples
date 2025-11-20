using System.Drawing;               // for Color
using Aspose.Svg;                    // SvgDocument
using Aspose.Svg.Saving;             // XpsSaveOptions

class Program
{
    static void Main()
    {
        // Load the SVG file
        var svgDoc = new SvgDocument("input.svg");

        // Create XPS save options and customise a few settings
        var xpsOptions = new XpsSaveOptions
        {
            BackgroundColor = Color.White,   // fill page background with white
            HorizontalResolution = 200,      // 200 dpi for internal raster images
            VerticalResolution   = 200
        };

        // Save the document as XPS using the options above
        svgDoc.Save("output.xps", xpsOptions);

        System.Console.WriteLine("SVG has been saved to XPS.");
    }
}
