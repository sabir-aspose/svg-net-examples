using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <pattern> element.
        //    • patternContentUnits = userSpaceOnUse
        //    • patternUnits        = objectBoundingBox (just to show another call)
        var patternBuilder = new SVGPatternElementBuilder()
                                 .PatternContentUnits(CoordinateUnits.UserSpaceOnUse)
                                 .PatternUnits(CoordinateUnits.ObjectBoundingBox);

        // 3. Convert the builder into a concrete SVGPatternElement.
        //    (The Build() method is part of the builder API – it returns the element.)
        SVGPatternElement pattern = patternBuilder.Build();

        // 4. Add a simple rectangle inside the pattern so we can see the effect.
        var rectInPattern = (SVGRectElement)doc.CreateElement("rect");
        rectInPattern.X.BaseVal = 0;
        rectInPattern.Y.BaseVal = 0;
        rectInPattern.Width.BaseVal = 20;
        rectInPattern.Height.BaseVal = 20;
        rectInPattern.Fill.BaseVal = "red";
        pattern.AppendChild(rectInPattern);

        // 5. Append the pattern to the <defs> section of the document.
        var defs = (SVGDefsElement)doc.CreateElement("defs");
        defs.AppendChild(pattern);
        doc.Root.AppendChild(defs);

        // 6. Create a shape that uses the pattern as its fill.
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.X.BaseVal = 0;
        rect.Y.BaseVal = 0;
        rect.Width.BaseVal = 200;
        rect.Height.BaseVal = 100;
        rect.Fill.BaseVal = $"url(#{pattern.Id.BaseVal})";   // reference the pattern
        doc.Root.AppendChild(rect);

        // 7. Save the SVG file.
        doc.Save("PatternContentUnitsExample.svg");
        Console.WriteLine("SVG file created.");
    }
}
