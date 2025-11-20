using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file.
        var doc = new SVGDocument("input.svg");

        // 2. Create SVGZ save options.
        var gzOptions = new SVGZSaveOptions
        {
            // Optional: convert all text to paths.
            VectorizeText = true
        };

        // 3. Save the document as a compressed SVGZ file.
        doc.Save("output.svgz", gzOptions);

        Console.WriteLine("Saved compressed SVGZ to output.svgz");
    }
}
