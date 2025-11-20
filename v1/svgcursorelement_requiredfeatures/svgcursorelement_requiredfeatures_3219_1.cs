using System;
using Aspose.Svg;                 // core Aspose.SVG namespace
using Aspose.Svg.Dom;             // DOM classes (SVGCursorElement, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a <cursor> element.
        // (The loading API is part of Aspose.SVG – the focus here is on RequiredFeatures.)
        var document = new SVGDocument("cursor-example.svg");

        // Find the first <cursor> element in the document.
        // The exact way to locate the element (e.g., GetElementsByTagName) is standard DOM usage.
        SVGCursorElement cursor = (SVGCursorElement)document.RootElement
                                            .GetElementsByTagName("cursor")[0];

        // Read the required‑features list.
        SVGStringList required = cursor.RequiredFeatures;

        // Output the feature strings (if any).
        Console.WriteLine("requiredFeatures for the <cursor> element:");
        foreach (string feature in required)
        {
            Console.WriteLine("  " + feature);
        }
    }
}
