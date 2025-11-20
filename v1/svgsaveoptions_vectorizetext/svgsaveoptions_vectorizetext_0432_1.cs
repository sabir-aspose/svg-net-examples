using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an SVG that contains <text> elements
        var document = new SVGDocument("input.svg");

        // Create save options and enable text‑to‑path conversion
        var saveOptions = new SVGSaveOptions
        {
            VectorizeText = true          // replace <text> with <path>
        };

        // Save the modified SVG
        document.Save("output_vectorized.svg", saveOptions);

        Console.WriteLine("Saved SVG with text vectorized to paths.");
    }
}
