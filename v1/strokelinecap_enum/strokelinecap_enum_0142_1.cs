using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builder types and the extension method
using Aspose.Svg.Rendering;       // for saving the document

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a simple horizontal line (a <path> element).
        //    PathBuilder implements IAttributeSetter, so we can use the extension.
        var line = new PathBuilder(svgDoc)
                       .MoveTo(20, 50)          // move to start point
                       .LineTo(280, 50)         // draw line to end point
                       .Stroke("steelblue")     // line colour
                       .StrokeWidth(12)         // line thickness
                       .StrokeLineCap(StrokeLineCap.Round); // <-- apply the enum

        // 3. Add the built element to the document.
        svgDoc.Root.AppendChild(line.Build());

        // 4. Save the SVG file.
        svgDoc.Save("LineWithRoundCap.svg");

        Console.WriteLine("SVG saved – check LineWithRoundCap.svg");
    }
}
