using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (width/height are optional)
        var doc = new Document();
        var root = doc.RootElement;               // <svg> element

        // 2. Build a <defs> element and give it an id
        var defsBuilder = new SVGDefsElementBuilder()
                             .Attribute("id", "myDefs");

        // 3. Build the <defs> element inside the document
        SVGDefsElement defs = defsBuilder.Build(doc);

        // 4. (Optional) Add a reusable symbol inside <defs>
        var symbolBuilder = new SVGSymbolElementBuilder()
                                .Attribute("id", "star")
                                .Attribute("viewBox", "0 0 100 100")
                                .Attribute("preserveAspectRatio", "xMidYMid meet");

        // Add a simple path to the symbol (using the generic Attribute method)
        var pathBuilder = new SVGPathElementBuilder()
                              .Attribute("d", "M50,0 L61,35 H98 L68,57 L79,91 L50,70 L21,91 L32,57 L2,35 H39 Z")
                              .Attribute("fill", "gold");

        // Build the symbol and its child path, then attach them
        SVGSymbolElement symbol = symbolBuilder.Build(doc);
        symbol.AppendChild(pathBuilder.Build(doc));
        defs.AppendChild(symbol);   // <symbol> becomes a child of <defs>

        // 5. Attach the <defs> element to the root <svg>
        root.AppendChild(defs);

        // 6. Use the defined symbol elsewhere (e.g., via <use>)
        var useBuilder = new SVGUseElementBuilder()
                            .Attribute("href", "#star")
                            .Attribute("x", "10")
                            .Attribute("y", "10")
                            .Attribute("width", "80")
                            .Attribute("height", "80");

        root.AppendChild(useBuilder.Build(doc));

        // 7. Save the SVG file
        doc.Save("defs_example.svg");
    }
}
