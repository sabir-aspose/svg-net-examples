using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Create save‑options for plain SVG
        var saveOptions = new SVGSaveOptions();   // derives from SaveOptions
        saveOptions.VectorizeText = true;        // replace text elements with paths

        // 3. Save the document using the options
        doc.Save("output.svg", saveOptions);

        Console.WriteLine("SVG saved with VectorizeText = true");
    }
}
