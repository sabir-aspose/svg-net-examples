using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder for a <textPath> element
        var textPathBuilder = new SVGTextPathElementBuilder()
                                 // start the text 40 px from the beginning of the path
                                 .StartOffset(40, LengthType.Px);

        // The builder now contains a <textPath startOffset="40px"> element.
        // You can add it to an SVG document (omitted here because only the
        // StartOffset API is required for the demonstration).
    }
}
