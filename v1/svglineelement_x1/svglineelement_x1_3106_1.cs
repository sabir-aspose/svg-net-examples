using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <line> element
        var lineBuilder = new SVGLineElementBuilder()
            .X1(20, LengthType.Px)   // start‑point x‑coordinate
            .Y1(30, LengthType.Px)   // start‑point y‑coordinate
            .X2(180, LengthType.Px)  // end‑point x‑coordinate
            .Y2(150, LengthType.Px)  // end‑point y‑coordinate
            .Stroke("black")         // optional: line colour
            .StrokeWidth(2);         // optional: line thickness

        // 3. Append the built line to the root <svg> element
        doc.RootElement.AppendChild(lineBuilder.Build());

        // 4. Save the SVG file
        doc.Save("line_example.svg");
    }
}
