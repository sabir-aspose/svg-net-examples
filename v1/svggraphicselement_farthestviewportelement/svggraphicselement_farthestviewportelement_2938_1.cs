using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom;                 // SVG DOM types

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (the loading API is part of Aspose.SVG, not shown here).
        //    Assume we already have an SvgDocument instance called `doc`.
        SvgDocument doc = new SvgDocument("sample.svg");

        // 2. Find a graphics element inside the document.
        //    For the demo we take the first <rect> element.
        SVGGraphicsElement graphics = (SVGGraphicsElement)doc.GetElementsByTagName("rect")[0];

        // 3. Get the farthest viewport element.
        SVGElement farthestViewport = graphics.FarthestViewportElement;

        // 4. Show the result.
        if (farthestViewport == null)
        {
            Console.WriteLine("The element is the outermost <svg> – no farthest viewport.");
        }
        else
        {
            // The viewport is also an <svg> element; we can read its ID or other attributes.
            string id = farthestViewport.GetAttribute("id");
            Console.WriteLine($"Farthest viewport <svg> id = '{id}'");
        }
    }
}
