using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element
        Element root = doc.RootElement;

        // Get every <rect> element in the document, in document order
        HTMLCollection rects = root.GetElementsByTagName("rect");

        Console.WriteLine($"Found {rects.Length} <rect> element(s).");

        // Iterate through the collection and print each rectangle's width attribute
        for (int i = 0; i < rects.Length; i++)
        {
            // The collection returns generic Node objects; cast to Element to access attributes
            Element rect = (Element)rects.Item(i);
            string width = rect.GetAttribute("width");   // GetAttribute is part of the Element API
            Console.WriteLine($"Rect #{i + 1}: width = {width}");
        }
    }
}
