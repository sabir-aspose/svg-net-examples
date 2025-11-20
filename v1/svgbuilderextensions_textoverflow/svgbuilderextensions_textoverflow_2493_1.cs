using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder (any builder that implements
        // IAttributeSetter / IPresentationAttributeSetter can be used)
        var svgBuilder = new SVGDocumentBuilder()
            // Add a text element that is deliberately too long for the viewBox
            .AddText(
                content: "This is a very long piece of text that will overflow",
                x: 10,                     // X‑position
                y: 30,                     // Y‑position
                fontSize: 14)              // Font size

            // Tell the renderer to show overflow as an ellipsis
            .TextOverflow(TextOverflow.Ellipsis);

        // Build the SVG document and save it
        var svgDocument = svgBuilder.Build();          // Build() returns an SVGDocument
        svgDocument.Save("text-overflow-example.svg");
    }
}
