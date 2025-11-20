using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Create an empty SVG document
var doc = new Document();

// 2. Build a <symbol> element
var symbolBuilder = new SVGSymbolElementBuilder()
    .Attribute("id", "mySymbol")          // give the symbol an id
    .Attribute("viewBox", "0 0 100 100"); // optional viewBox

// 3. Build the symbol and add it to the document root
SVGSymbolElement symbol = symbolBuilder.Build(doc);
doc.RootElement.AppendChild(symbol);

// 4. (Optional) Add a simple child shape to the symbol.
//    Here we use a generic element builder to create a <rect>.
var rectBuilder = new SVGRectElementBuilder()
    .Attribute("x", "10")
    .Attribute("y", "10")
    .Attribute("width", "80")
    .Attribute("height", "80")
    .Attribute("fill", "orange");

SVGRectElement rect = rectBuilder.Build(symbol);
symbol.AppendChild(rect);

// 5. Save the SVG
doc.Save("symbol-example.svg");
