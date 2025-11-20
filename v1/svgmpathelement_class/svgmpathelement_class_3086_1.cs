using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that already contains a <mpath> element.
        // (sample.svg must have something like: <mpath href="#myPath"/> )
        var doc = new SVGDocument("sample.svg");

        // Retrieve the first <mpath> element in the document.
        // GetElementsByTagName returns a NodeList; we cast the first item.
        var mpath = (SVGMPathElement)doc.GetElementsByTagName("mpath")[0];

        // ---- read‑only information that the class guarantees ----
        Console.WriteLine($"Base URI of the document : {mpath.BaseURI}");
        Console.WriteLine($"Number of child elements   : {mpath.ChildElementCount}");

        // The href attribute is stored in the generic Attributes collection.
        var hrefAttr = mpath.Attributes.GetNamedItem("href");
        Console.WriteLine($"href attribute value      : {hrefAttr?.NodeValue}");

        // (optional) Save the document unchanged – just to prove it works.
        doc.Save("output.svg");
    }
}
