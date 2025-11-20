using System;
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
                                .RefX(0, LengthType.Px)          // reference point X
                                .RefY(0, LengthType.Px)          // reference point Y
                                .Attribute("id", "mySymbol")     // give it an id for later use
                                .Attribute("viewBox", "0 0 100 100");

        // 3. Materialise the symbol inside the document
        SVGSymbolElement symbol = symbolBuilder.Build(doc);

        // (Optional) Add a simple rectangle inside the symbol
        // Here we use the generic Document API because the builder for <rect> is not shown in the context.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "lightblue");
        symbol.AppendChild(rect);

        // 4. Use the symbol somewhere else in the SVG
        var use = doc.CreateElement("use");
        use.SetAttribute("href", "#mySymbol");   // reference the symbol
        use.SetAttribute("x", "150");
        use.SetAttribute("y", "0");
        doc.RootElement.AppendChild(use);

        // 5. Save the SVG
        doc.Save("symbol_example.svg");
    }
}
