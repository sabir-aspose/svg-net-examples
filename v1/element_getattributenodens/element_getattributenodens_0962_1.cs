using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a namespaced attribute.
        // Example SVG content:
        // <svg xmlns="http://www.w3.org/2000/svg"
        //      xmlns:xlink="http://www.w3.org/1999/xlink">
        //   <image xlink:href="logo.png" width="100" height="100"/>
        // </svg>
        var doc = new SVGDocument("sample.svg");

        // Find the first <image> element.
        var image = (SVGElement)doc.RootElement.GetElementsByTagName("image")[0];

        // Retrieve the 'href' attribute that lives in the XLink namespace.
        const string xlinkNs = "http://www.w3.org/1999/xlink";
        var hrefAttr = image.GetAttributeNodeNS("href", xlinkNs);

        if (hrefAttr != null)
        {
            Console.WriteLine($"xlink:href = {hrefAttr.Value}");
        }
        else
        {
            Console.WriteLine("The attribute xlink:href was not found.");
        }
    }
}
