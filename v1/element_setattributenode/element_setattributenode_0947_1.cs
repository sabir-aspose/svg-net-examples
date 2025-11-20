using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;                     // <svg> element

        // 2. Create a <rect> element and add it to the SVG root
        var rect = doc.CreateElement("rect");
        root.AppendChild(rect);

        // 3. Create an attribute node (e.g., fill="red")
        Attr fillAttr = doc.CreateAttribute("fill");
        fillAttr.Value = "red";

        // 4. Attach the attribute node to the <rect> using SetAttributeNode
        rect.SetAttributeNode(fillAttr);   // replaces any existing "fill" attribute

        // 5. (Optional) Verify that the attribute is present
        Console.WriteLine(rect.GetAttribute("fill")); // prints "red"

        // 6. Save the SVG to a file
        doc.Save("output.svg");
    }
}
