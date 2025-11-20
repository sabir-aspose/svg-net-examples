using Aspose.Svg.Builder;      // contains SVGCircleElementBuilder
using Aspose.Svg;               // for LengthType enum

class Program
{
    static void Main()
    {
        // Create a builder for a <circle> element
        var circleBuilder = new SVGCircleElementBuilder()
                                .Cx(120, LengthType.Px)   // centre X = 120 px
                                .Cy(80,  LengthType.Px)   // centre Y = 80 px
                                .R(50,  LengthType.Px);   // radius = 50 px

        // At this point `circleBuilder` holds a fully‑configured circle.
        // The built SVGCircleElement can be added to an SVGDocument
        // (the exact Add/Build call is part of the higher‑level API and
        // is not shown in the retrieved documentation).
    }
}
