using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load (or create) an SVG document
        var doc = new SVGDocument();

        // Create a simple rectangle that will be masked
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "steelblue");
        doc.RootElement.AppendChild(rect);

        // Define a mask element (normally you would add <mask id="myMask">…</mask> to the defs)
        // For the demo we only need its id – the actual mask content is omitted.
        var maskId = "myMask";

        // Build the CSS mask string
        var maskBuilder = new MaskBuilder()
            .MaskSourceId(maskId)          // reference the <mask> element
            .Position(0, LengthType.Px)   // optional – set mask position
            .RepeatStyle(RepeatStyle.Repeat); // repeat both horizontally & vertically

        string maskCss = maskBuilder.Build(); // e.g. "mask: url(#myMask) repeat;"

        // Apply the mask to the rectangle via the style attribute
        rect.SetAttribute("style", $"mask: {maskCss}");

        // Save the SVG (optional – just to see the result)
        doc.Save("masked.svg");
    }
}
