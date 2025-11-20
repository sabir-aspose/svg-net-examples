using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document from a file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // 2. The root element of an SVG document is always an SVGSVGElement
        SVGSVGElement rootSvg = (SVGSVGElement)doc.RootElement;

        // 3. Example: read the absolute base URI of the document
        string baseUri = rootSvg.BaseURI;
        Console.WriteLine($"Base URI: {baseUri}");

        // 4. Example: enumerate the attributes of the <svg> element
        var attrs = rootSvg.Attributes;
        Console.WriteLine("Attributes on <svg> element:");
        foreach (var name in attrs.Keys)
        {
            Console.WriteLine($"  {name} = {attrs[name].Value}");
        }

        // (If a property named X existed, you would access it here, e.g.:
        //  var x = rootSvg.X; )
    }
}
