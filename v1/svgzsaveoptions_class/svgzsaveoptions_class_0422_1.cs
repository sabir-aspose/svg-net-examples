using System;
using Aspose.Svg;
using Aspose.Svg.Saving;          // SVGZSaveOptions lives here

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file
        var document = new SvgDocument("input.svg");

        // 2. Create SVGZ save options
        var svgzOptions = new SVGZSaveOptions
        {
            // Optional: convert all text to paths
            VectorizeText = true
        };

        // 3. Save the document as a compressed SVGZ file
        document.Save("output.svgz", svgzOptions);

        Console.WriteLine("Saved compressed SVGZ file to output.svgz");
    }
}
