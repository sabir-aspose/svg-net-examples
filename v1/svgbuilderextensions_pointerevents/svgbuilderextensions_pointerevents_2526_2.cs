using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a rectangle (any builder that implements the required interfaces works).
        var rectBuilder = new SVGRectBuilder()
            .X(10).Y(20)               // position
            .Width(150).Height(80)     // size
            .Fill("orange");           // visual style

        // 3. Set the pointer‑events attribute – only the painted (filled) area will receive clicks.
        rectBuilder.PointerEvents(PointerEvents.VisiblePainted);

        // 4. Add the built rectangle to the document.
        doc.RootElement.AppendChild(rectBuilder.Build());

        // 5. Save the SVG file.
        doc.Save("pointer-events-example.svg");
    }
}
