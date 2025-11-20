using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Find the element you want to delete.
        //    For example, remove the first <rect> element.
        Element rect = doc.QuerySelector("rect");
        if (rect != null)
        {
            // 3. Remove the element from the DOM
            rect.Remove();          // <-- Element.Remove()
        }

        // 4. Save the modified SVG
        doc.Save("output.svg");
    }
}
