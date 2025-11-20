using System.Drawing;               // for Color
using Aspose.Svg;                    // core SVG classes
using Aspose.Svg.Builder;            // builder extensions
using Aspose.Svg.Builder.Enums;      // StrokeLineJoin enum (if needed)

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var svg = new SvgDocument();

        // Build a rectangle and style its stroke.
        // The builder chain uses:
        //   AddRect   – creates a <rect> element
        //   Stroke    – sets the “stroke” colour
        //   StrokeWidth – sets the “stroke-width”
        //   StrokeLineJoin – sets the “stroke-linejoin” attribute
        svg.Root()
           .AddRect(x: 20, y: 20, width: 160, height: 100)
           .Stroke(Color.Crimson)
           .StrokeWidth(8)                     // 8 px wide stroke
           .StrokeLineJoin(StrokeLineJoin.Bevel); // corner style

        // Save the SVG to a file
        svg.Save("rectangle_with_bevel_join.svg");
    }
}
