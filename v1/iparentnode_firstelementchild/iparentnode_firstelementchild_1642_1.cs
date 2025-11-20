using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM interfaces (IParentNode, Element)

class FirstElementChildDemo
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        SvgDocument doc = new SvgDocument("sample.svg");

        // The root <svg> element implements IParentNode
        IParentNode root = doc.RootElement;

        // Get the first element child of the root (e.g. <rect>, <g>, <path> …)
        Element firstChild = root.FirstElementChild;

        if (firstChild != null)
        {
            Console.WriteLine($"First element tag: {firstChild.TagName}");
        }
        else
        {
            Console.WriteLine("The root element has no element children.");
        }
    }
}
