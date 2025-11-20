using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Dom;           // DOM interfaces (IParentNode, Element, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG file (the document itself implements IParentNode)
        SvgDocument doc = new SvgDocument("sample.svg");

        // The root element (<svg>) also implements IParentNode
        IParentNode root = doc.RootElement;

        // Find the first <rect> that has the CSS class "highlight"
        Element highlightedRect = root.QuerySelector("rect.highlight");

        if (highlightedRect != null)
        {
            // Retrieve an attribute of the found element
            string fill = highlightedRect.GetAttribute("fill");
            Console.WriteLine($"First matching <rect> fill colour: {fill}");
        }
        else
        {
            Console.WriteLine("No <rect class=\"highlight\"> element was found.");
        }
    }
}
