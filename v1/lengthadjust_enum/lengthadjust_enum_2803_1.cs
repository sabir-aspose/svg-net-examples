using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Create a <text> element
        var text = (SvgTextElement)doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "40");
        text.TextContent = "Hello, Aspose.SVG!";

        // 3. Specify the desired length (e.g., 300 user units)
        text.SetAttribute("textLength", "300");

        // 4. Choose how the length is adjusted – using the LengthAdjust enum
        LengthAdjust adjustMode = LengthAdjust.SpacingAndGlyphs;   // or LengthAdjust.Spacing
        // The SVG attribute expects the lower‑case string value
        text.SetAttribute("lengthAdjust", adjustMode.ToString().ToLowerInvariant());

        // 5. Add the text element to the SVG root
        doc.RootElement.AppendChild(text);

        // 6. Save the SVG to a file (or stream)
        doc.Save("LengthAdjustExample.svg");
        Console.WriteLine("SVG file created.");
    }
}
