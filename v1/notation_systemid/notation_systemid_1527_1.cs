using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a DTD with a notation declaration.
        // (Replace the path with your own SVG file.)
        var doc = new SVGDocument("sample-with-notation.svg");

        // The document type (<!DOCTYPE …>) holds the collection of notations.
        DocumentType docType = doc.Doctype;

        if (docType != null && docType.Notations.Count > 0)
        {
            // Iterate over all notations defined in the DTD.
            foreach (Notation notation in docType.Notations)
            {
                // SystemId may be null if the notation has no system identifier.
                string sysId = notation.SystemId;

                Console.WriteLine($"Notation name : {notation.Name}");
                Console.WriteLine($"System ID     : {(sysId ?? "<none>")}");
                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine("No notations found in the SVG document.");
        }
    }
}
