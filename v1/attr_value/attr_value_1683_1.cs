using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");   // sample.svg must exist on disk

        // Find the first <rect> element (any element works)
        var rect = (SvgRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Get the "width" attribute object
        Attr widthAttr = rect.GetAttributeNode("width");

        // 1. Read the current value
        Console.WriteLine($"Original width: {widthAttr.Value}");

        // 2. Change the value
        widthAttr.Value = "250";

        // Verify the change
        Console.WriteLine($"Updated width: {widthAttr.Value}");

        // (Optional) Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
