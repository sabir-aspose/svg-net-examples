using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a <line> element:
        //    start point (x1=20, y1=30)
        //    end   point (x2=180, y2=150)
        var lineBuilder = new SVGLineElementBuilder()
            .X1(20)                     // x‑coordinate of start point
            .Y1(30)                     // y‑coordinate of start point
            .X2(180)                    // x‑coordinate of end point
            .Y2(150, LengthType.Px)    // y‑coordinate of end point (pixels)
            .Stroke("black")           // optional: line colour
            .StrokeWidth(2);            // optional: line thickness

        // 3. Append the line to the root <svg> element.
        doc.RootElement.AppendChild(lineBuilder.Build());

        // 4. Save the SVG to a file.
        doc.Save("line_example.svg");
        Console.WriteLine("SVG with a line saved as line_example.svg");
    }
}
