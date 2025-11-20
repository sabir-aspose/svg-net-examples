using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;            // DOM classes (SVGDocument, SVGGeometryElement)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any file that contains a <path> element)
        //    The SvgDocument class is part of Aspose.SVG and provides the DOM.
        SvgDocument doc = new SvgDocument("sample.svg");

        // 2. Find the first geometry element – here we look for a <path>.
        //    The GetElementsByTagName method returns a collection of nodes.
        var pathNode = doc.RootElement.GetElementsByTagName("path")[0] as SVGGeometryElement;

        if (pathNode == null)
        {
            Console.WriteLine("No <path> element found.");
            return;
        }

        // 3. Ask the element for its total length.
        float totalLength = pathNode.GetTotalLength();

        // 4. Output the result.
        Console.WriteLine($"Total length of the path: {totalLength} user units");
    }
}
