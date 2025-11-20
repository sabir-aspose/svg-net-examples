using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Dom;           // DOM‑related types (SVGDocument, SVGElement, …)

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG that contains a <cursor> element.
        //    (Replace the path with your own file.)
        SVGDocument doc = new SVGDocument("cursor-example.svg");

        // 2. Find the first <cursor> element in the document.
        //    The DOM API returns generic SVGElement objects – we cast to SVGCursorElement.
        SVGCursorElement cursor = doc.GetElementsByTagName("cursor")[0] as SVGCursorElement;
        if (cursor == null)
        {
            Console.WriteLine("No <cursor> element found.");
            return;
        }

        // 3. Read the current X coordinate (the ‘x’ attribute).
        //    X is an SVGAnimatedLength; its BaseVal holds the actual length value.
        SVGAnimatedLength xAnimated = cursor.X;
        Console.WriteLine($"Original cursor X = {xAnimated.BaseVal.Value}{xAnimated.BaseVal.Unit}");

        // 4. (Optional) Change the X coordinate – this updates the underlying attribute.
        //    Here we set it to 20 px.
        xAnimated.BaseVal.Value = 20;
        xAnimated.BaseVal.Unit = SVGLengthUnit.PX;   // unit can be PX, EM, etc.

        // 5. Save the modified SVG.
        doc.Save("cursor-modified.svg");
        Console.WriteLine("Modified SVG saved as 'cursor-modified.svg'.");
    }
}
