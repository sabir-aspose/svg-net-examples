using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions
using Aspose.Svg.Dom;              // SVGDocument, etc.

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a simple polyline (a V‑shape) using the path builder
        //    The builder implements IAttributeSetter & IPresentationAttributeSetter
        var pathBuilder = new SVGPathElementBuilder(doc.Root)
            .MoveTo(20, 20)          // start point
            .LineTo(80, 20)          // first segment
            .LineTo(50, 80)          // second segment – creates a sharp corner
            .StrokeWidth(5)          // set stroke width (method from context)
            .StrokeLineJoin(StrokeLineJoin.Miter) // ensure a miter join
            .StrokeMiterlimit(3);    // <-- our focus: limit the miter length

        // 3. Append the built element to the SVG root
        doc.Root.AppendChild(pathBuilder.Build());

        // 4. Save the SVG file
        doc.Save("MiterLimitExample.svg");
        Console.WriteLine("SVG saved.");
    }
}
