using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Views;   // IWindow lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into a Document object.
        //    (The constructor that takes a file path is part of Aspose.SVG – it is the usual way to obtain a Document.)
        Document svgDoc = new Document("sample.svg");

        // 2. Retrieve the default view (window) of the document.
        IWindow defaultView = svgDoc.DefaultView;

        // 3. Check whether a browsing context exists.
        if (defaultView != null)
        {
            Console.WriteLine("The SVG document has an associated window.");
            // You can now use members of IWindow (e.g., size, scroll, etc.) if needed.
        }
        else
        {
            Console.WriteLine("No browsing context – DefaultView is null.");
        }
    }
}
