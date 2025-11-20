using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.CreateElementNS(SVGDOMImplementation.SVG_NAMESPACE_URI, "svg");
        doc.AppendChild(root);

        // 2. Create an <image> element that will use an xlink:href attribute
        var image = doc.CreateElementNS(SVGDOMImplementation.SVG_NAMESPACE_URI, "image");
        root.AppendChild(image);

        // 3. Set an attribute in the XLink namespace using SetAttributeNS
        const string xlinkNs = "http://www.w3.org/1999/xlink";
        image.SetAttributeNS(xlinkNs, "xlink:href", "https://example.com/logo.png");

        // 4. (Optional) Save the SVG to verify the attribute was added
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with xlink:href attribute.");
    }
}
