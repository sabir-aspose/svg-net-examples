using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Create a <rect> element
        Element rect = doc.CreateElement("rect");
        rect.SetAttribute("width",  "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill",   "lightgray");

        // 3. Create a custom attribute with CreateAttribute
        Attr customAttr = doc.CreateAttribute("data-id");
        customAttr.Value = "rect-01";

        // 4. Attach the attribute to the element
        rect.SetAttributeNode(customAttr);

        // 5. Add the element to the SVG root
        doc.DocumentElement.AppendChild(rect);

        // 6. Save the SVG file
        doc.Save("output.svg");
        Console.WriteLine("SVG written to output.svg");
    }
}
