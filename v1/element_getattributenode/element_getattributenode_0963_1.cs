using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG file
        var doc = new SVGDocument();
        doc.Load("sample.svg");               // <-- your SVG file path

        // Get the first <rect> element (any element works)
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Retrieve the attribute node for "width"
        Attr widthAttr = rect.GetAttributeNode("width");

        if (widthAttr != null)
        {
            Console.WriteLine($"Width attribute found: {widthAttr.Value}");
            // Example of modifying the attribute value
            widthAttr.Value = "200";
        }
        else
        {
            Console.WriteLine("The element has no 'width' attribute.");
        }

        // Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
