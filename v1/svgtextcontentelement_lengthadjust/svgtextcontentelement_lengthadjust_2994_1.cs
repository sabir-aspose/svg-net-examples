using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple path that the text will follow
        var path = new SvgPathElement(doc);
        path.SetAttribute("id", "myPath");                     // needed for href
        path.SetAttribute("d", "M10,80 L300,80");               // a horizontal line
        doc.RootElement.AppendChild(path);

        // 3. Build a <textPath> element and set length‑adjustment
        var textPath = new SVGTextPathElementBuilder(doc)
            .Href("#myPath")                                    // reference the path above
            .TextLength(250, LengthType.Px)                     // desired length
            .LengthAdjust(LengthAdjust.SpacingAndGlyphs)        // <-- set lengthAdjust
            .TextContent("Text stretched to a given length")   // the actual text
            .Build();                                           // create the DOM element

        doc.RootElement.AppendChild(textPath);

        // 4. Read back the LengthAdjust value (SVGAnimatedEnumeration)
        var lengthAdjustEnum = (SVGAnimatedEnumeration)textPath.LengthAdjust;
        Console.WriteLine($"lengthAdjust = {lengthAdjustEnum.BaseVal}"); // 1 = spacingAndGlyphs

        // 5. Save the SVG (optional)
        doc.Save("LengthAdjustExample.svg");
    }
}
