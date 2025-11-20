using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a document builder
        var docBuilder = new SvgDocumentBuilder();

        // Add the root <svg> element
        docBuilder.AddSvg(svg =>
        {
            // Inside <svg> add a <rect> element
            svg.AddRect(rect =>
            {
                // Configure the rectangle – the exact setters are provided by
                // SVGRectElementBuilder (e.g. X, Y, Width, Height, Fill, etc.).
                // Here we just illustrate the typical calls:

                rect.SetX(10);          // X‑coordinate of the upper‑left corner
                rect.SetY(20);          // Y‑coordinate of the upper‑left corner
                rect.SetWidth(200);     // Rectangle width
                rect.SetHeight(100);    // Rectangle height
                rect.SetFill("steelblue"); // Fill colour
            });
        });

        // Build the SVG document and save it
        var svgDocument = docBuilder.Build();
        svgDocument.Save("rectangle.svg");
    }
}
