using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class NotationPublicIdDemo
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file path)
        var svgDoc = new SVGDocument("sample-with-dtd.svg");

        // 2. Get the DocumentType node that holds the DTD information
        DocumentType docType = svgDoc.Doctype;
        if (docType == null)
        {
            Console.WriteLine("No DTD (DocumentType) found in the SVG.");
            return;
        }

        // 3. Iterate over the notations declared in the DTD
        //    (the Notations collection is part of DocumentType in the DOM)
        foreach (Notation notation in docType.Notations)
        {
            // 4. Read the public identifier – may be null
            string publicId = notation.PublicId;

            Console.WriteLine($"Notation name : {notation.Name}");
            Console.WriteLine($"Public Id     : {(publicId ?? "<none>")}");
            Console.WriteLine(new string('-', 30));
        }
    }
}
