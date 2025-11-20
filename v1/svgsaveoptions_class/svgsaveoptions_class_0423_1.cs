using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file
        var doc = new SVGDocument("input.svg");

        // 2. Create save options and change a setting
        var saveOpts = new SVGSaveOptions
        {
            // Convert all text to outlines (paths)
            VectorizeText = true
        };

        // 3. Save the document with the options
        doc.Save("output.svg", saveOpts);

        Console.WriteLine("SVG saved with VectorizeText = true.");
    }
}
