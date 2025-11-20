using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document.
        var doc = new Document();

        // 2️⃣ Build a <symbol> element with a viewBox of (0,0,200,100).
        var symbolBuilder = new SVGSymbolElementBuilder()
                                .ViewBox(0, 0, 200, 100)   // sets the viewBox attribute
                                .Attribute("id", "mySymbol"); // give it an id

        // 3️⃣ Append the symbol to the root <svg> element.
        doc.RootElement.AppendChild(symbolBuilder.Build(doc));

        // 4️⃣ Retrieve the created symbol element.
        var symbol = (SVGSymbolElement)doc.GetElementById("mySymbol");

        // 5️⃣ Read its viewBox via the ViewBox property.
        SVGAnimatedRect viewBox = symbol.ViewBox;
        var rect = viewBox.BaseVal;   // BaseVal holds the actual numbers

        Console.WriteLine($"Symbol viewBox = {rect.X} {rect.Y} {rect.Width} {rect.Height}");
        // Output: Symbol viewBox = 0 0 200 100
    }
}
