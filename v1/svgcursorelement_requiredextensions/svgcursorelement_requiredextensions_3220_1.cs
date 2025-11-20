using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Dom;             // DOM classes (SVGDocument, SVGCursorElement)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a <cursor> element.
        //    (Replace "cursor.svg" with the path to your SVG.)
        SVGDocument doc = new SVGDocument("cursor.svg");

        // 2. Find the first <cursor> element in the document.
        //    The DOM API provides GetElementsByTagName – it returns a collection.
        var cursorElements = doc.GetElementsByTagName("cursor");
        if (cursorElements.Count == 0)
        {
            Console.WriteLine("No <cursor> element found.");
            return;
        }

        // 3. Cast the first element to SVGCursorElement.
        SVGCursorElement cursor = cursorElements[0] as SVGCursorElement;
        if (cursor == null)
        {
            Console.WriteLine("Element is not a SVGCursorElement.");
            return;
        }

        // 4. Read the RequiredExtensions property.
        SVGStringList required = cursor.RequiredExtensions;

        // 5. Output the extensions (if any).
        if (required.Count == 0)
        {
            Console.WriteLine("<cursor> does not specify requiredExtensions.");
        }
        else
        {
            Console.WriteLine("<cursor> requires the following extensions:");
            foreach (string ext in required)
            {
                Console.WriteLine("  - " + ext);
            }
        }
    }
}
