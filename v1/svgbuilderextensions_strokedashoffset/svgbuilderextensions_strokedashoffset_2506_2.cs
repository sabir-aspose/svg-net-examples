using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Rendering;   // for LengthType

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a simple line element.
        //    The builder returned by `AddLine` implements IAttributeSetter &
        //    IPresentationAttributeSetter, so we can call StrokeDashoffset on it.
        doc.Root()
           .AddLine(10, 10, 200, 10)          // x1, y1, x2, y2
           .Stroke("black")                   // set stroke colour
           .StrokeWidth(4)                     // 4 px wide line
           .StrokeDashArray(10, 5)             // dash pattern: 10 px dash, 5 px gap
           .StrokeDashoffset(8, LengthType.Px) // shift the pattern by 8 px
           .Build();                           // finalize the element

        // 3. Save the SVG file.
        doc.Save("LineWithDashOffset.svg");
    }
}
