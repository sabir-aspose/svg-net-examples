using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <text> element.
        //    (The file can be any SVG – here we create one on‑the‑fly.)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a <text> element and set lengthAdjust = "spacingAndGlyphs".
        var text = (SVGTextElement)doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "40");
        text.SetAttribute("font-size", "24");
        text.SetAttribute("textLength", "200");                     // desired length
        text.SetAttribute("lengthAdjust", "spacingAndGlyphs");      // ← our target value
        text.TextContent = "Aspose.SVG demo";

        root.AppendChild(text);

        // 3. Retrieve the lengthAdjust attribute as a ushort.
        //    The DOM returns the numeric value defined by the constant.
        ushort lengthAdjustValue = text.GetAttribute("lengthAdjust")
                                        .ToUShort();   // conversion helper

        // 4. Compare it with the provided constant.
        if (lengthAdjustValue == SVGTextContentElement.LENGTHADJUST_SPACINGANDGLYPHS)
        {
            Console.WriteLine("lengthAdjust is set to spacingAndGlyphs.");
        }
        else
        {
            Console.WriteLine("lengthAdjust has a different value.");
        }

        // 5. (Optional) Show the computed text length after the adjustment.
        float computedLength = text.GetComputedTextLength();
        Console.WriteLine($"Computed text length = {computedLength}");
    }
}
