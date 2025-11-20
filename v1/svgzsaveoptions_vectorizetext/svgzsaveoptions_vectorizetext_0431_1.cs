using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        var doc = new SVGDocument("input.svg");

        // Create SVGZ save options and enable text‑to‑path conversion
        var options = new SVGZSaveOptions
        {
            VectorizeText = true   // replace <text> with <path>
        };

        // Save the document as a compressed SVGZ file
        doc.Save("output.svgz", options);

        Console.WriteLine("Saved with text vectorized.");
    }
}
