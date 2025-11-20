using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.SvgDocument;   // for Document class (namespace may vary)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <symbol> element.
        //    - Set the reference point (refX = 30 px, refY = 15 px).
        //    - Add a simple rectangle inside the symbol for illustration.
        var symbolBuilder = new SVGSymbolElementBuilder()
                                .RefX(30, LengthType.Px)   // ← sets refX
                                .RefY(15, LengthType.Px); // optional, sets refY

        // Build the symbol and attach it to the document.
        var symbol = symbolBuilder.Build(doc);
        doc.RootElement.AppendChild(symbol);

        // 3. (Optional) Use the symbol with a <use> element to see the effect.
        var useBuilder = new SVGUseElementBuilder()
                            .Href("#" + symbol.Id)   // reference the symbol by its ID
                            .X(100)                  // position where the reference point aligns
                            .Y(50);
        var use = useBuilder.Build(doc);
        doc.RootElement.AppendChild(use);

        // 4. Save the SVG file.
        doc.Save("symbol_with_refx.svg");
        Console.WriteLine("SVG saved.");
    }
}
