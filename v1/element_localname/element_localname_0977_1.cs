using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var doc = new SVGDocument("sample.svg");

        // Get *all* elements in document order
        HTMLCollection allElements = doc.GetElementsByTagName("*");

        // Iterate and print the local name of each element
        foreach (Node node in allElements)
        {
            // Cast to Element – only ELEMENT_NODE objects are returned here
            var element = (Element)node;
            Console.WriteLine($"Element: <{element.LocalName}>");
        }
    }
}
