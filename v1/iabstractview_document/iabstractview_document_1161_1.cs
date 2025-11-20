using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Views;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file – the Document implements IDocumentView.
        Document svgDoc = new Document("sample.svg");

        // 2. Get the default view of the document (an IAbstractView).
        IAbstractView defaultView = svgDoc.DefaultView;

        // 3. From the view obtain its source DocumentView.
        IDocumentView sourceDocView = defaultView.Document;

        // 4. Demonstrate that the source view belongs to the same document.
        Console.WriteLine("Document root element name: " +
                          sourceDocView.RootElement.NodeName);
    }
}
