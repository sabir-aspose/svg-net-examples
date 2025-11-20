using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG file (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // Get any graphics element – here we look for an element with id="rect1"
        // (any element that derives from SVGElement works)
        SVGElement element = doc.GetElementById("rect1") as SVGElement;

        if (element == null)
        {
            Console.WriteLine("Element with id='rect1' not found.");
            return;
        }

        // The viewport that governs this element
        SVGElement viewport = element.ViewportElement;

        if (viewport == null)
        {
            Console.WriteLine("The element is the outermost <svg> – no viewport.");
        }
        else
        {
            // NodeName gives the tag name (e.g., "svg")
            Console.WriteLine($"Viewport element tag: {viewport.NodeName}");
        }
    }
}
