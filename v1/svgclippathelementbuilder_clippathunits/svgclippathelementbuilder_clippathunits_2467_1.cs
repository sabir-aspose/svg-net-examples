using Aspose.Svg;
using Aspose.Svg.Builder;

class ClipPathDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <clipPath> element.
        var clipPathBuilder = new SVGClipPathElementBuilder()
            // Use the ObjectBoundingBox coordinate system (0‑1 range).
            .ClipPathUnits(CoordinateUnits.ObjectBoundingBox);

        // 3. Add a simple rectangle to the clipping path.
        //    (The rectangle builder is inherited from SVGElementBuilder.)
        clipPathBuilder.AddRectangle(0, 0, 100, 100);

        // 4. Append the constructed <clipPath> to the SVG root.
        doc.Root.AppendChild(clipPathBuilder.Build());

        // 5. Apply the clip‑path to a shape (e.g., a circle) in the same document.
        var circleBuilder = new SVGCircleElementBuilder()
            .CenterX(50).CenterY(50).Radius(40)
            .ClipPath("url(#" + clipPathBuilder.Id + ")"); // reference the clipPath

        doc.Root.AppendChild(circleBuilder.Build());

        // 6. Save the SVG file.
        doc.Save("clipPathExample.svg");
    }
}
