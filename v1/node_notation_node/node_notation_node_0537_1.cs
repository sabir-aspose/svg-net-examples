using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file if needed)
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Get the DocumentType (contains DTD info, may be null)
        DocumentType docType = svgDoc.Doctype;
        if (docType == null)
        {
            Console.WriteLine("No DTD – therefore no notation nodes.");
            return;
        }

        // 3. Iterate over the Notation collection of the DTD
        foreach (Notation notation in docType.Notations)
        {
            // 4. Verify the node type using the constant
            if (notation.NodeType == Node.NOTATION_NODE)
            {
                Console.WriteLine($"Notation found: Name = {notation.NodeName}");
            }
        }
    }
}
