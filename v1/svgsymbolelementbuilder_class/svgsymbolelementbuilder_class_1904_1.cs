using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <symbol> element
        var symbolBuilder = new SVGSymbolElementBuilder()
            .Attribute("id", "myStar")                 // give the symbol an id
            .Attribute("viewBox", "0 0 100 100");      // define its coordinate system

        // 3. Materialise the symbol inside the document
        SVGSymbolElement symbol = symbolBuilder.Build(doc);

        // 4. (Optional) Add the symbol to the <defs> section so it can be reused
        //    The Document class always contains a <defs> element; we can append to it.
        doc.RootElement.AppendChild(symbol);

        // 5. Use the symbol somewhere else in the SVG
        var useBuilder = new SVGUseElementBuilder()
            .Attribute("href", "#myStar")   // reference the symbol by its id
            .Attribute("x", "10")
            .Attribute("y", "20")
            .Attribute("width", "80")
            .Attribute("height", "80");

        var useElement = useBuilder.Build(doc);
        doc.RootElement.AppendChild(useElement);

        // 6. Save the SVG file
        doc.Save("symbol_example.svg");
    }
}
