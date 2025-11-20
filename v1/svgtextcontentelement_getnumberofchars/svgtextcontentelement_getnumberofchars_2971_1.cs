using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <text> element.
        // (Replace the path with your own SVG file.)
        var doc = new SVGDocument("sample.svg");

        // Find the first <text> element – it derives from SVGTextContentElement.
        var textElement = doc.RootElement.GetElementsByTagName("text")[0] as SVGTextElement;
        if (textElement == null)
        {
            Console.WriteLine("No <text> element found.");
            return;
        }

        // Get the number of characters (UTF‑16 code units) that the element can render.
        long charCount = textElement.GetNumberOfChars();

        Console.WriteLine($"The <text> element contains {charCount} character(s).");
    }
}
