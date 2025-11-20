using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        var doc = new SVGDocument("input.svg");

        // Create save‑options and enable text‑to‑path conversion
        var saveOpts = new SVGSaveOptions
        {
            VectorizeText = true          // replace <text> with <path>
        };

        // (optional) inspect the resource‑handling options object
        var resOpts = saveOpts.ResourceHandlingOptions;
        Console.WriteLine($"Resource handling options object type: {resOpts.GetType().Name}");

        // Save the document – external resources will be written to a sibling folder
        doc.Save("output.svg", saveOpts);

        Console.WriteLine("SVG saved with VectorizeText = true.");
    }
}
