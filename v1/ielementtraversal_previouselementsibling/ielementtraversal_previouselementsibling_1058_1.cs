using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // IElementTraversal lives here

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");   // <-- your SVG file

        // Get the root <svg> element
        Element root = doc.DocumentElement;

        // Assume the SVG has at least two child elements (e.g., <rect>, <circle>)
        // Get the first child element
        Element firstChild = root.FirstElementChild;   // from IElementTraversal

        // Get the next sibling (second element)
        Element secondChild = firstChild.NextElementSibling; // also from IElementTraversal

        // Now use PreviousElementSibling to go back to the first element
        Element backToFirst = secondChild.PreviousElementSibling;

        Console.WriteLine("First child tag : " + firstChild.TagName);
        Console.WriteLine("Second child tag: " + secondChild.TagName);
        Console.WriteLine("Previous of second: " + (backToFirst != null ? backToFirst.TagName : "null"));
    }
}
