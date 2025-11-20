using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Views;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG file on disk)
        Document svgDoc = new Document("sample.svg");

        // The Document implements IDocumentView, so we can cast to it
        IDocumentView docView = svgDoc as IDocumentView;

        if (docView != null && docView.DefaultView != null)
        {
            // Obtain the default view of the document
            IAbstractView view = docView.DefaultView;

            // For demonstration, just print the view's type name
            Console.WriteLine($"Default view type: {view.GetType().FullName}");
        }
        else
        {
            Console.WriteLine("Document does not provide a default view.");
        }
    }
}
