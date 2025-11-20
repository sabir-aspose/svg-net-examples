using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder for a <symbol> element.
        // SVGSymbolElementBuilder implements the required interfaces,
        // so the RefX extension method is available.
        var symbolBuilder = new SVGSymbolElementBuilder()
                                .Id("mySymbol")                     // optional id
                                .ViewBox(0, 0, 100, 100);           // optional viewBox

        // -------------------------------------------------
        // Set the reference‑point X coordinate (refX)
        // -------------------------------------------------
        // 40 px will be written as:  refX="40px"
        symbolBuilder.RefX(40, LengthType.Px);

        // (You can also set refY in the same way)
        // symbolBuilder.RefY(20, LengthType.Px);

        // Add a simple rectangle inside the symbol (just to have content)
        symbolBuilder.AddRect(
            x: 0, y: 0,               // position
            width: 100, height: 100, // size
            fill: "none",
            stroke: "green",
            style: "stroke-width:2");

        // At this point the builder contains a <symbol> element whose
        // XML looks like:
        // <symbol id="mySymbol" viewBox="0 0 100 100" refX="40px">
        //     <rect x="0" y="0" width="100" height="100"
        //           fill="none" stroke="green" style="stroke-width:2"/>
        // </symbol>

        // The symbol can later be added to an SVG document via SVGBuilder,
        // but the code above already demonstrates the use of RefX.
    }
}
