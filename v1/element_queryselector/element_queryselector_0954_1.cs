using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // DOM classes (Element, NodeList, …)

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var doc = new SvgDocument("sample.svg");

        // The root <svg> element – the starting point for the query
        Element root = doc.RootElement;

        // 1️⃣ Find the first element with class="highlight"
        Element highlighted = root.QuerySelector(".highlight");

        if (highlighted != null)
        {
            Console.WriteLine("Found element: " + highlighted.NodeName);
        }
        else
        {
            Console.WriteLine("No element with class \"highlight\" was found.");
        }

        // 2️⃣ Find the first <rect> that is a direct child of a <g> element
        Element rectInGroup = root.QuerySelector("g > rect");
        if (rectInGroup != null)
        {
            Console.WriteLine("Found <rect> inside <g>: " + rectInGroup.NodeName);
        }
    }
}
