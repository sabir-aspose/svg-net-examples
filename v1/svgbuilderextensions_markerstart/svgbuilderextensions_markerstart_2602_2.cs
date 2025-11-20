using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // -------------------------------------------------
        // 1️⃣ Define a marker that will be used at the start
        // -------------------------------------------------
        doc.Root
            .AddMarker(m =>                     // ← SVGBuilderExtensions.AddMarker
                m.Id("arrow")                  // give the marker an id
                 .MarkerUnits(MarkerUnits.StrokeWidth) // ← SVGMarkerElementBuilder.MarkerUnits
                 .MarkerWidth(10)              // ← SVGMarkerElementBuilder.MarkerWidth (default Px)
                 .MarkerHeight(10));           // ← SVGMarkerElementBuilder.MarkerHeight

        // -------------------------------------------------
        // 2️⃣ Create a simple line and attach the marker
        // -------------------------------------------------
        doc.Root
            .AddPath(p =>                     // typical path builder (available in Aspose.SVG)
                p.D("M20,20 L200,20")        // move to (20,20) then line to (200,20)
                 .Stroke("black")
                 .StrokeWidth(2)
                 .MarkerStart("arrow"));      // ← SVGBuilderExtensions.MarkerStart

        // Save the result
        doc.Save("marker-start-example.svg");
    }
}
