using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;   // for LengthAdjust enum

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a <path> that will be used by <textPath>
        var pathBuilder = doc.RootElement()
            .Path()
            .MoveTo(10, 80)
            .CubicBezierTo(150, 0, 250, 160, 400, 80)   // a simple curve
            .PathLength(500);   // optional, just for illustration

        // Build a <text> element with a <textPath> that uses the path above
        doc.RootElement()
            .Text()
            .TextPath()
                .Href("#myPath")                     // reference the path by id
                .TextLength(300, LengthType.Px)      // desired total length
                .LengthAdjust(LengthAdjust.Spacing)  // <-- the API we are demonstrating
                .Content("Hello Aspose.SVG!");       // the actual text

        // Save the SVG
        doc.Save("TextPathLengthAdjust.svg");
    }
}
