using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a browsing context (required to obtain a Document)
        IBrowsingContext context = BrowsingContext.New();

        // 2. Load an SVG file (or create an empty one)
        Document doc = context.ActiveDocument;
        doc.Load("sample.svg");          // any valid SVG file

        // 3. Subscribe to the OnEmptied event
        doc.OnEmptied += Document_OnEmptied;

        // 4. Remove all child nodes – this will fire the event
        while (doc.FirstChild != null)
            doc.RemoveChild(doc.FirstChild);
    }

    // 5. Event handler that runs when the document becomes empty
    private static void Document_OnEmptied(DOMEvent evt)
    {
        Console.WriteLine("The SVG document is now empty.");
    }
}
