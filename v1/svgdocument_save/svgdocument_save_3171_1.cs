using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. Prepare save options (optional)
        var saveOpts = new SVGSaveOptions
        {
            // Example: convert all text elements to vector paths
            VectorizeText = true
        };

        // 3. Save the document as a plain SVG file.
        //    Resources (images, fonts, …) will be placed in "output_files" folder.
        doc.Save("output.svg", saveOpts);

        Console.WriteLine("SVG saved to output.svg");
    }
}
