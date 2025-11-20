using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // DOM types (SVGDocument, SVGImageElement)

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG that contains an <image> element.
        //    (Replace the path with a real file on your machine.)
        SVGDocument doc = new SVGDocument("sample.svg");

        // 2. Find the first <image> element in the document.
        //    GetElementsByTagName returns a live NodeList.
        var images = doc.GetElementsByTagName("image");
        if (images.Length == 0)
        {
            Console.WriteLine("No <image> element found.");
            return;
        }

        // 3. Cast the node to SVGImageElement to access the X property.
        SVGImageElement imgElem = (SVGImageElement)images[0];

        // 4. Read the X coordinate.
        //    X is an SVGAnimatedLength – its BaseVal holds the actual length value.
        SVGAnimatedLength xAnim = imgElem.X;
        SVGLength xLength = xAnim.BaseVal;   // Base (static) value
        float xValue = xLength.Value;        // numeric value in user‑space units

        Console.WriteLine($"Image X position = {xValue} {xLength.UnitType}");
    }
}
