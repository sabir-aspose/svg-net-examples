using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <text> element that will contain the tspan
        var textBuilder = new SVGTextElementBuilder()
            .Attribute("x", "50")          // position of the text block
            .Attribute("y", "100")
            .Attribute("font-size", "24")
            .Attribute("fill", "black");

        // 3. Build a <tspan> element
        var tspanBuilder = new SVGTSpanElementBuilder()
            // optional: add an <a> (hyperlink) inside the tspan
            .AddA(a => a
                .Attribute("href", "https://example.com")
                .Attribute("target", "_blank"))
            // optional: add a <script> inside the tspan (demo purpose)
            .AddScript(s => s
                .Attribute("type", "application/ecmascript")
                .AddText("console.log('tspan script executed');"));

        // 4. Convert builders to real SVG elements
        var textElement  = textBuilder.Build(doc);
        var tspanElement = tspanBuilder.Build(doc);

        // 5. Set the actual text content of the tspan
        tspanElement.TextContent = "Hello, Aspose.SVG!";

        // 6. Assemble the hierarchy: <text> → <tspan>
        textElement.AppendChild(tspanElement);
        doc.RootElement.AppendChild(textElement);

        // 7. Save the SVG file
        doc.Save("tspan_example.svg");
        Console.WriteLine("SVG saved as tspan_example.svg");
    }
}
