using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into a Document
        Document svgDoc = new Document("sample.svg");

        // 2. Create a Window (the rendering context) for that document
        using (IWindow window = svgDoc.CreateWindow())
        {
            // 3. Ask the window to evaluate a media query
            MediaQueryList mql = window.MatchMedia("(max-width: 500px)");

            // 4. Access the Document that the MediaQueryList is bound to
            Document associatedDoc = mql.Document;

            // 5. Show some information – here we print the root element name
            Console.WriteLine($"Root element: {associatedDoc.RootElement.NodeName}");
            Console.WriteLine($"Media query matches: {mql.Matches}");
        }
    }
}
