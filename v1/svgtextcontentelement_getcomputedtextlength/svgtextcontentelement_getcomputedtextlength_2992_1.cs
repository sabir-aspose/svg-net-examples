using System;
using Aspose.Svg;                     // core SVG API
using Aspose.Svg.Dom;                // DOM classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <text> (or any element that derives from SVGTextContentElement)
        var textElement = doc.RootElement.GetElementsByTagName("text")[0] 
                         as SVGTextContentElement;

        if (textElement == null)
        {
            Console.WriteLine("No <text> element found.");
            return;
        }

        // 3. Ask the element for its computed text length
        double length = textElement.GetComputedTextLength();

        // 4. Output the result
        Console.WriteLine($"Computed text length: {length} user‑space units");
    }
}
