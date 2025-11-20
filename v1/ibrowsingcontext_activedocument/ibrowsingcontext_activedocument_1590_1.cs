using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file – this creates a Document instance.
        Document svgDoc = new Document("sample.svg");

        // 2. Obtain the browsing context that owns the document.
        //    (In Aspose.SVG a Document implements IBrowsingContext via its DefaultView.)
        IBrowsingContext browsingContext = svgDoc.DefaultView;

        // 3. Retrieve the active document from the context.
        Document activeDoc = browsingContext.ActiveDocument;

        // 4. Use the active document – for example, print the root element name.
        Console.WriteLine($"Root element: {activeDoc.DocumentElement?.NodeName}");
    }
}
