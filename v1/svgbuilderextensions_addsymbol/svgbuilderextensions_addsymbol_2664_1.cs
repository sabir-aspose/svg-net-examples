using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var document = new SVGDocument();

        // Start building the document
        var builder = new SVGDocumentBuilder(document);

        // Add the root <svg> element
        builder.AddSvg(svg =>
        {
            // Add a <symbol> element inside the <svg>
            svg.AddSymbol(symbol =>
            {
                // ---- configure the symbol here ----
                // Example: give it an id (the Id method is part of the symbol builder)
                symbol.Id("myStar");

                // Example: add a simple path that draws a star.
                // The AddPath method belongs to the symbol builder as well.
                symbol.AddPath(p => p
                    .D("M10 0 L12 7 H19 L13 11 L15 18 L10 14 L5 18 L7 11 L1 7 H8 Z")
                    .Fill("gold"));
                // ------------------------------------
            });
        });

        // Save the SVG file
        document.Save("symbol-example.svg");
    }
}
