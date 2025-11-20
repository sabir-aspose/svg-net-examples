using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var document = new Document();

        // 2. Build a <symbol> element
        var symbolBuilder = new SVGSymbolElementBuilder()
            .RefX(10)                     // optional – set reference X
            .RefY(20, LengthType.Px)      // <-- set refY = 20 px
            .Attribute("id", "mySymbol"); // give the symbol an id

        // 3. Add some graphics to the symbol (e.g., a rectangle)
        var rectBuilder = new SVGRectElementBuilder()
            .X(0).Y(0).Width(40).Height(30)
            .Attribute("fill", "orange");

        // 4. Assemble the symbol: add the rectangle as a child
        symbolBuilder.Build(document).AppendChild(rectBuilder.Build(document));

        // 5. Add the symbol to the root <svg> element
        document.RootElement.AppendChild(symbolBuilder.Build(document));

        // 6. Use the symbol somewhere in the same document
        var useBuilder = new SVGUseElementBuilder()
            .Href("#mySymbol")
            .X(50).Y(50);
        document.RootElement.AppendChild(useBuilder.Build(document));

        // 7. Save the SVG
        document.Save("symbol_refy_example.svg", new SvgSaveOptions());
    }
}
