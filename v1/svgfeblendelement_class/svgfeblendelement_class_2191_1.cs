using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;          // for NodeList, NamedNodeMap

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a filter with <feBlend>.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <feBlend> element in the document.
        //    (XPath is not shown in the extracted docs, so we walk the tree.)
        SVGFEBlendElement blend = null;
        var allElements = doc.GetElementsByTagName("feBlend");
        if (allElements.Length > 0)
            blend = (SVGFEBlendElement)allElements[0];

        if (blend == null)
        {
            Console.WriteLine("<feBlend> element not found.");
            return;
        }

        // 3. Output some useful information.
        Console.WriteLine("Base URI: " + blend.BaseURI);
        Console.WriteLine("Number of child nodes: " + blend.ChildElementCount);

        // 4. Read the standard filter attributes (in, in2, mode).
        NamedNodeMap attrs = blend.Attributes;
        Console.WriteLine("in   = " + attrs.GetNamedItem("in")?.Value);
        Console.WriteLine("in2  = " + attrs.GetNamedItem("in2")?.Value);
        Console.WriteLine("mode = " + attrs.GetNamedItem("mode")?.Value);
    }
}
