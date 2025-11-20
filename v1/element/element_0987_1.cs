using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // IElementTraversal lives here

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element
        Element root = doc.RootElement;

        Console.WriteLine($"Root element: {root.NodeName}");
        Console.WriteLine($"Child element count: {root.ChildElementCount}");

        // First child element (e.g. a <g> or <path>)
        Element firstChild = root.FirstElementChild;
        if (firstChild != null)
            Console.WriteLine($"First child tag: {firstChild.NodeName}");

        // Find an element by its id attribute
        Element logo = root.GetElementById("logo");
        if (logo != null && logo.HasAttribute("fill"))
            Console.WriteLine($"Logo fill attribute: {logo.GetAttribute("fill")}");

        // List all <rect> elements in the document
        HTMLCollection rects = root.GetElementsByTagName("rect");
        Console.WriteLine($"Number of <rect> elements: {rects.Length}");
    }
}
