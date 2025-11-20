using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load or create a document that will contain the <use> element.
        var doc = new Document();                     // empty SVG document

        // 2. Create a <symbol> (or any other element) that we will reuse.
        var symbol = new SVGSymbolElementBuilder()
                         .Id("myStar")               // give it an id
                         .AddPath("M10,0 L12,8 L20,8 L13,12 L15,20 L10,15 L5,20 L7,12 L0,8 L8,8 Z")
                         .Build(doc);
        doc.RootElement.AppendChild(symbol);

        // 3. Build the <use> element that references the symbol.
        var use = new SVGUseElementBuilder()
                      .Href("#myStar")               // reference the symbol by id
                      .Attribute("x", "50")          // optional extra attributes
                      .Attribute("y", "30")
                      .Build(doc);                   // creates the SVGUseElement

        // 4. Insert the <use> element into the document.
        doc.RootElement.AppendChild(use);

        // 5. Save the SVG (optional – just to see the result).
        doc.Save("output.svg");
    }
}
