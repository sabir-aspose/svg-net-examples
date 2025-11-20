using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;          // for Color, Paint, LengthType, etc.
using OneOf;                       // required for the OneOf<> parameters

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document builder (root <svg> element)
        var svgBuilder = new SVGDocumentBuilder()
            .AddRoot()                     // creates the <svg> root
            .Width(500).Height(200);       // set canvas size (optional)

        // 2. Add a <text> element with content and a few attributes
        svgBuilder.AddText(
            content: "Hello Aspose.SVG!",
            x: (50, LengthType.Px),        // x‑position = 50 px
            y: (100, LengthType.Px),       // y‑position = 100 px
            fontSize: (24, LengthType.Px), // 24 px font size
            fontStyle: FontStyle.Normal,
            fontFamily: "Arial",
            fontWeight: FontWeight.Bold,
            fill: Color.Blue,              // blue fill colour
            stroke: null,                  // no stroke
            id: "greeting",
            extend: tb => tb                // optional extra configuration
                .TextAnchor("middle")      // centre‑align the text
        );

        // 3. Build the SVG document and save it
        var document = svgBuilder.Build();
        document.Save("text-example.svg");
    }
}
