using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes
using Aspose.Svg.Dom.Svg;      // SVG element classes (including SVGCursorElement)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <cursor> element.
        //    (The exact loading method is part of Aspose.SVG’s API – here we just show the call.)
        SVGDocument doc = new SVGDocument("sample-with-cursor.svg");

        // 2. Find the first <cursor> element in the document.
        //    GetElementsByTagName returns a collection of DOM nodes; we cast the first one.
        SVGCursorElement cursor = (SVGCursorElement)doc.RootElement
                                            .GetElementsByTagName("cursor")[0];

        // 3. Read the xlink:href attribute via the Href property.
        SVGAnimatedString hrefAnimated = cursor.Href;

        // 4. The actual URL string is stored in the BaseVal of SVGAnimatedString.
        //    (BaseVal is the static (non‑animated) value of the attribute.)
        string href = hrefAnimated.BaseVal;

        Console.WriteLine($"Cursor points to: {href}");
    }
}
