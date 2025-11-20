using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;          // for the fluent builder extensions
using Aspose.Svg.Dom.Svg;          // SVG element types
using Aspose.Svg.DataTypes;       // LengthType enum

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document with a <text> element.
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // Build a <text> element, set its position and a custom textLength of 200 px.
        var textBuilder = root.CreateElement<SvgTextElement>()
                              .SetAttribute("x", "10")
                              .SetAttribute("y", "50")
                              .SetTextContent("Aspose.SVG")
                              .TextLength(200, LengthType.Px);   // <-- sets textLength

        // Append the built element to the SVG root.
        root.AppendChild(textBuilder);

        // 2. Access the same element later and read its TextLength property.
        var textElem = (SVGTextContentElement)doc.GetElementsByTagName("text")[0];
        SVGAnimatedLength length = textElem.TextLength;   // read‑only property

        Console.WriteLine($"textLength attribute = {length.ToString()}");
        // Output: textLength attribute = 200px

        // (Optional) Save the SVG to verify the attribute is written.
        doc.Save("output.svg");
    }
}
