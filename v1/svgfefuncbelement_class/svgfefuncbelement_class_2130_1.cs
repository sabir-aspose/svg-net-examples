using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;          // for NodeList, NamedNodeMap, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a filter with <feFuncB>.
        var doc = new SVGDocument("sample.svg");

        // 2. Locate the first <feFuncB> element (SVGFEFuncBElement).
        //    The DOM API works like the standard W3C DOM.
        var funcB = doc.GetElementsByTagName("feFuncB")[0] as SVGFEFuncBElement;

        if (funcB != null)
        {
            // 3. Read the read‑only Amplitude property.
            //    It returns an SVGValueType; we can call ToString() for a textual representation.
            Console.WriteLine($"feFuncB amplitude = {funcB.Amplitude}");
        }
        else
        {
            Console.WriteLine("No <feFuncB> element found in the document.");
        }
    }
}
