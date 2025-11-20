using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a <rect> element and set a vertical corner radius of 12 px.
        //    (Only the Ry call is required for this demo – other attributes
        //    like X, Y, Width, Height can be added in the same chain if needed.)
        var rectBuilder = new SVGRectElementBuilder()
                              .Ry(12);               // ry = 12px (default LengthType.Px)

        // 3. Build the element and add it to the document.
        //    The Build() method returns an SVGRectElement that can be appended.
        var rectElement = rectBuilder.Build();
        svgDoc.Root.AppendChild(rectElement);

        // 4. Save the SVG file.
        svgDoc.Save("RoundedRect.svg");
    }
}
