using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a rectangle and set its pointer‑events to VisiblePainted.
        var rectBuilder = new RectBuilder()
            .X(20).Y(20)               // position
            .Width(160).Height(100)    // size
            .Fill("orange")            // visual style
            .PointerEvents(PointerEvents.VisiblePainted); // ← the enum in action

        // 3. Add the built rectangle to the document.
        svgDoc.Root().AppendChild(rectBuilder.Build());

        // 4. Save the SVG file.
        svgDoc.Save("pointer-events-example.svg");
    }
}
