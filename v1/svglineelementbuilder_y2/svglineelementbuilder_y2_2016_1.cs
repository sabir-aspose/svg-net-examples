using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder for a <line> element
        var lineBuilder = new SVGLineElementBuilder()
            .X1(30)                     // start point X
            .Y1(40)                     // start point Y
            .X2(180)                    // end point   X
            .Y2(120, LengthType.Px);   // end point   Y (pixels)

        // The builder now holds a fully‑configured line element.
        // You can add it to an SVG document (e.g. doc.Root.AppendChild(lineBuilder.Element))
        // and then save the document – the exact code for creating/saving the document
        // is the same as for any other Aspose.SVG object.
    }
}
