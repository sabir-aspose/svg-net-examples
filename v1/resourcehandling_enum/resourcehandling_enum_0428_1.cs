using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load the source SVG
        var svgDoc = new SVGDocument("input.svg");

        // 2. Create save options and set the desired handling
        var saveOpts = new SvgSaveOptions
        {
            // Embed all external resources (images, fonts, etc.) into the output file
            ResourceHandling = ResourceHandling.Embed
        };

        // 3. Save the SVG – resources will be embedded according to the enum value
        svgDoc.Save("output_embedded.svg", saveOpts);

        Console.WriteLine("SVG saved with resources embedded.");
    }
}
