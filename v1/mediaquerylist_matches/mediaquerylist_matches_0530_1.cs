using System;
using Aspose.Svg;               // Document, etc.
using Aspose.Svg.Window;        // IWindow, MediaQueryList

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        Document svgDoc = new Document("sample.svg");

        // 2. Obtain a window object that can evaluate media queries.
        //    The Document implements IDocumentView, which gives access to a window.
        //    (The exact way to get the window may differ in your project.)
        IWindow window = svgDoc.Window;   // <-- assume Window property exists

        // 3. Create a MediaQueryList for the desired query.
        //    Example: check if the viewport width is 600 px or less.
        MediaQueryList mql = window.MatchMedia("(max-width: 600px)");

        // 4. Read the Matches property.
        bool doesMatch = mql.Matches;

        // 5. Output the result.
        Console.WriteLine($"Does the SVG match '(max-width: 600px)'? {doesMatch}");
    }
}
