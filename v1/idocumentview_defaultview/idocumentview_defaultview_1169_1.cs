using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Views;

class Program
{
    static void Main()
    {
        // Load an SVG file – SvgDocument implements IDocumentView
        var svg = new SvgDocument("sample.svg");

        // Cast the document to IDocumentView to access the view API
        IDocumentView docView = svg as IDocumentView;
        if (docView == null)
        {
            Console.WriteLine("The document does not support DOM Views.");
            return;
        }

        // Retrieve the default abstract view (may be null)
        IAbstractView defaultView = docView.DefaultView;

        if (defaultView == null)
        {
            Console.WriteLine("No default view is associated with this SVG.");
            return;
        }

        // The view knows which document it belongs to
        IDocumentView ownerDocView = defaultView.Document;

        // Simple verification that the view points back to the same document
        bool sameDocument = ReferenceEquals(docView, ownerDocView);
        Console.WriteLine($"Default view type : {defaultView.GetType().Name}");
        Console.WriteLine($"View's document is the original document: {sameDocument}");
    }
}
