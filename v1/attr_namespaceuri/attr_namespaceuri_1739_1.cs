using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a namespaced attribute (xlink:href)
        // Example SVG snippet:
        // <svg xmlns:xlink="http://www.w3.org/1999/xlink">
        //   <image xlink:href="picture.png" width="100" height="100"/>
        // </svg>
        SvgDocument doc = new SvgDocument("sample.svg");

        // Get the first <image> element (any element works for the demo)
        Element image = (Element)doc.RootElement.FirstChild;

        // Find the attribute named "xlink:href"
        // The attribute collection is part of the Element class.
        Attr hrefAttr = null;
        foreach (Attr a in image.Attributes)
        {
            if (a.Name == "xlink:href")
            {
                hrefAttr = a;
                break;
            }
        }

        if (hrefAttr != null)
        {
            // Print the attribute name and its namespace URI
            Console.WriteLine($"Attribute name   : {hrefAttr.Name}");
            Console.WriteLine($"Namespace URI    : {hrefAttr.NamespaceURI ?? "null"}");
        }
        else
        {
            Console.WriteLine("Attribute 'xlink:href' not found.");
        }
    }
}
