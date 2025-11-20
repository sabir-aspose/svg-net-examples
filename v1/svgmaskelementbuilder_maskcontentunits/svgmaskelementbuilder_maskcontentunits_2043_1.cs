using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a <mask> element.
        var maskBuilder = new SVGMaskElementBuilder()
            .MaskContentUnits(CoordinateUnits.ObjectBoundingBox)   // ← set coordinate system
            .MaskUnits(CoordinateUnits.UserSpaceOnUse);           // optional, set maskUnits

        // 3. Add a simple rectangle to the mask (using the generic SVGElementBuilder for brevity).
        var rect = new SVGRectElementBuilder()
            .X(0).Y(0).Width(1).Height(1)   // coordinates are in the chosen maskContentUnits
            .Fill("white")
            .Build();

        // 4. Append the rectangle to the mask and the mask to the document.
        maskBuilder.AppendChild(rect);
        var mask = maskBuilder.Build();
        doc.RootElement.AppendChild(mask);

        // 5. Use the mask on a red circle.
        var circle = new SVGCircleElementBuilder()
            .Cx(50).Cy(50).R(40)
            .Fill("red")
            .Mask($"url(#{mask.Id})")   // reference the mask by its generated ID
            .Build();

        doc.RootElement.AppendChild(circle);

        // 6. Save the SVG.
        doc.Save("mask-example.svg");
    }
}
