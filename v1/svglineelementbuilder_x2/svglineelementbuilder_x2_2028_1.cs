using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a builder for an SVG <line> element.
        var lineBuilder = new SVGLineElementBuilder()
            .X1(40)                     // start point x‑coordinate (default unit = px)
            .X2(180, LengthType.Px);   // end point x‑coordinate (explicitly using pixels)

        // 2. At this stage the builder holds a line element with its x‑coordinates set.
        //    You could now add the built element to an SVG document, e.g.:
        //    var doc = new SVGDocument();
        //    doc.Root.AppendChild(lineBuilder.Build());

        // For this minimal demo we only show the use of X2.
    }
}
